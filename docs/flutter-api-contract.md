# HealthyPlatform API - contract for the Flutter client (HealthyLife)

This document records the decisions behind the changes made for the Flutter team's request
(Dec 12, 2026) and its follow-up (Dec 13, 2026). The machine-readable contract is
`docs/swagger.json`.

## The one response envelope

Every endpoint that returns data wraps it in a single envelope:

```json
{ "succeeded": true, "message": "...", "error": null, "data": { } }
```

* `data` is the typed body described in `swagger.json` for each operation.
* Failures return `succeeded: false`, `message` with a human-readable reason (Arabic), and
  `error` as a list of strings.
* **400 is the canonical error envelope.** Automatic model-validation errors (missing or
  invalid fields) now return the same envelope instead of the ASP.NET `{"errors": {...}}` map,
  so the client only needs to read `error[]`.
* **401 has no body.** A missing, invalid or expired access token returns a bare 401.
* Endpoints documented as **204** (logout, delete account, mark notification read) return no body.

## Registration: two steps, OTP kept

The existing flow is kept; it was not replaced with single-step registration.

1. `POST /api/Auth/register` with the account fields. Response: `data` is a message string.
   No account exists yet; a pending registration row is created and a code is emailed.
2. `POST /api/Auth/verify-registration-otp` with `{email, otp}`. On success the account is
   created and the response `data` is an `AuthResponseDto` with `token`, `refreshToken`,
   `refreshTokenExpiresAt`, `userId`, `userName`, `email`, `role`.
3. `POST /api/Auth/resend-registration-otp` with `{email}` - **new endpoint**. Re-sends a code
   for the same pending registration.

OTP rules: 6 digits, valid for 10 minutes, one pending registration per email (registering the
same email again replaces the code). The client needs a code screen between steps 1 and 2.

## Tokens

* `POST /api/Auth/login`, `verify-registration-otp` and `google-login` now return
  `refreshToken` and `refreshTokenExpiresAt` next to the existing `token`.
* `POST /api/Auth/refresh` with `{refreshToken}` returns
  `{accessToken, refreshToken, refreshTokenExpiresAt}`, or **401** when the token is invalid,
  revoked or expired.
* Refresh tokens are single-use: the old one is revoked on every refresh, so always store the
  new one. Lifetime is 30 days.
* `POST /api/Auth/logout` with `{refreshToken}` revokes it and returns **204**.
* `DELETE /api/Auth/account` with `{password}` deletes the account and all of its data and
  returns **204**. A wrong password returns 400 with the envelope.
* `POST /api/Auth/change-password` was already implemented and keeps the same envelope. Three
  things were wrong with it and are fixed (Dec 12, second round):

  * A correct current password was rejected when the client sent it with a stray space or a
    trailing newline (keyboard, autofill, a text field that does not trim). The handler now checks
    the password exactly as sent and, only if that fails, checks it again without leading and
    trailing whitespace. A wrong password still fails; a password that really contains edge
    whitespace still matches on the first check.
  * An account created with Google has no password on file, and Identity answered any current
    password with `Incorrect password.`. That account now gets a clear 400 instead: the account
    is Google-only and there is no password to change.
  * A new password rejected by the account rules and a wrong current password used to come back
    with the same `message`. They are now separate: `كلمة السر الحالية غير صحيحة` for a wrong
    current password, `كلمة السر الجديدة مرفوضة` with the rule errors in `error[]` for a new
    password that the rules reject.

  **Every failure is 400 with the envelope**, never 200 with `succeeded: false` inside: the action
  returns `200` only when the password actually changed. (Checked over HTTP: wrong current
  password 400, current password with a trailing space 200 and the new password works on the next
  login, new password too short 400, missing field 400.)

## Google sign-in: more than one client ID

`POST /api/Auth/google-login` validated the Google ID token against a single `GoogleAuth:ClientId`.
The Angular client and the newer client sign in with different Google OAuth client IDs, so every
token from the newer client was rejected with 400 `Google Token غير صالح أو منتهي الصلاحية` even
though the token itself was valid: Google.Apis.Auth compares the token's `aud` claim with the one
configured client ID and throws `InvalidJwtException` when it does not match, and that exception is
what the endpoint turns into that message.

The endpoint now accepts a **list** of client IDs. The route, the request DTO (`{idToken}`), the
response shape and every error message are unchanged, so no client change is needed.

Configuration (public values only, no secret):

| Key | Meaning |
| --- | --- |
| `GoogleAuth:ClientId` | The old single client ID. Still read exactly as before, and added to the list. |
| `GoogleAuth:ClientIds` | The list. A JSON array in `appsettings.json`. In Azure App Settings use `GoogleAuth__ClientIds__0`, `GoogleAuth__ClientIds__1`, ...; a single comma-separated value (`GoogleAuth__ClientIds=a,b`) also works. |

The audience a token is checked against is `ClientId` plus every entry of `ClientIds`, with
whitespace trimmed and duplicates removed, so an id that appears in both keys is only checked
once. `appsettings.json` now lists both client IDs, so the deployed app accepts both with no App
Settings step.

**Adding a third client ID later:** append it to the `ClientIds` array in `appsettings.json` (or
add `GoogleAuth__ClientIds__2` in Azure App Settings) and redeploy. No code change. The app logs
`Google client IDs loaded: N` at startup, so the deployed count is visible in the log stream.

If neither key has a value the endpoint rejects every token with the same 400 message as before.
That is deliberate: Google.Apis.Auth skips the audience check entirely when the trusted list is
empty, which would accept a Google token issued for any application.

`docs/swagger.json` does not change: same path, same DTO, same responses and status codes.
Regenerating it with the command below produces a byte-identical file.

## Enum numbers (confirmed against the code)

These are the values stored in the database and returned by the API. They are also published in
the `swagger.json` descriptions.

| Enum | Values |
| --- | --- |
| SleepQuality | 1 = Poor, 2 = Average, 3 = Good, 4 = Excellent |
| Gender | 1 = Male, 2 = Female |
| ActivityLevel | 1 = Sedentary, 2 = LightlyActive, 3 = ModeratelyActive, 4 = VeryActive, 5 = ExtraActive |
| Goal | 1 = WeightLoss, 2 = Maintenance, 3 = WeightGain |
| MealType | 1 = Breakfast, 2 = Lunch, 3 = Dinner, 4 = Snack |
| CardioActivityType | 1 = Indoor, 2 = Outdoor, 3 = Bodyweight |

**Two differences from the requirement message, worth reading twice:**

* SleepQuality: the message said `1 excellent ... 4 poor`. The code and the existing rows are
  the other way round: **1 = Poor, 4 = Excellent**. The enum was not renumbered, because that
  would silently flip every stored sleep record and every existing client.
* ActivityLevel: the message said `2 low, 3 moderate, 4 high`. The code has **five** levels
  starting at 1 (Sedentary), so low = 1 and high = 4, with 5 = ExtraActive on top.

Gender and Goal match the message exactly.

## Per-area endpoints

### Water

* `POST /api/Water` body `{amountMl, recordedAt?}` (recordedAt is ISO 8601 UTC). Response `data`
  contains the created row (`id`, `amountMl`, `recordedAt`) **and** today's summary, because the
  old Angular client reads the summary fields from the same response.
* `PUT /api/Water/{id}` body `{amountMl, recordedAt?}` - new endpoint, same response shape.
* `DELETE /api/Water/{id}` returns today's summary.
* `GET /api/Water/today` returns `goalMl`, `totalMl`, `remainingMl`, `percentCompleted` and
  `entries: [{id, amountMl, recordedAt, time}]`. `goalMl`/`totalMl` are aliases of the existing
  `dailyGoalMl`/`consumedMl`, kept so old clients keep working.
* A future `recordedAt` is rejected with 400.

### Sleep

* `POST /api/Sleep` body `{sleepDate, bedtime, wakeTime, quality, note?}`; response `data` is the
  saved row with `id` and the server-calculated `durationMinutes`.
* `PUT /api/Sleep/{id}` accepts the same body.
* `GET /api/Sleep` returns `id, sleepDate, bedtime, wakeTime, quality, note, durationMinutes`.
* `GET /api/Sleep/summary` now also returns `goalMinutes` (alias of `dailySleepGoalMinutes`).
* `note` is optional, max 500 characters.

### Cardio

Cardio is stored **per session**, one row per session, not one row per day. Two sessions on the
same day are two rows, each with its own type, duration, distance, calories and time (Dec 12
requirement).

* `POST /api/Cardio` body
  `{activityType, durationMinutes, distanceKm?, calories?, activityId?, met?, weightKg?, performedAt}`.
  Response `data` is the created session, with its `id`:

  ```json
  { "id": 41, "activityType": "outdoor", "activityTypeId": 2, "activityId": "running",
    "durationMinutes": 30, "met": 9.8, "weightKg": 78.5, "distanceKm": 5.0, "calories": 350,
    "performedAt": "2026-12-12T05:10:00Z", "date": "2026-12-12", "time": "07:10" }
  ```

  * `activityType` is required: the three types are the same in both apps, and walking or
    running are activities **inside** `outdoor`, carried by `activityId`.
  * `activityId` is the activity from your catalogue (`walking`, `running`, ...), max 50
    characters. Optional on input, so the old dashboard keeps working; without it a session is
    only "outdoor, 30 minutes".
  * `met` is the metabolic equivalent the calories were calculated with, stored with the session
    so old calorie numbers do not change when the catalogue changes. `weightKg` is the body
    weight used for that calculation, optional.
  * `durationMinutes` 1..600 per session (a day total is not bounded, because it is a sum).
    `distanceKm` 0..500 and `calories` 0..20000 are optional.
  * `performedAt` is required, ISO 8601 UTC, and must not be in the future (400 otherwise).
  * `date` and `time` are the Cairo date and time of `performedAt`, for display; `performedAt`
    is the stored value.
  * `activityId`, `met` and `weightKg` are returned by every read that returns sessions
    (`POST`, `GET /api/Cardio`, `PUT /api/Cardio/{id}`, `DELETE /api/Cardio/{id}` and
    `GET /api/Cardio/history`), so a session carries its full detail from one device to another.
    The daily total (`GET /api/Cardio/today`) stays a sum and does not carry them.
* `GET /api/Cardio?from=&to=` returns every session in the range, oldest first. `from` and `to`
  are `yyyy-MM-dd`, both ends included, matched on the Cairo date. No parameters: every session.
* `PUT /api/Cardio/{id}` takes the same body as `POST` and **replaces** the session: an optional
  field sent as `null` is cleared (including `activityId`, `met` and `weightKg`). 400 when the id
  does not belong to the caller.
* `DELETE /api/Cardio/{id}` deletes the session and returns the deleted session.
* `GET /api/Cardio/today` is now the **daily total over today's sessions**: `isDone`,
  `sessionCount`, `durationMinutes` (sum), `distanceKm` (sum, `null` if no session has one),
  `calories` (sum, `null` if none), and `activityType` / `activityTypeId` only when every session
  of the day has the same type (otherwise `null`).
* `PUT /api/Cardio/today` body `{durationMinutes, activityType?, activityId?, distanceKm?, calories?}`
  is kept for the existing Angular dashboard and **replaces all of today's sessions with a single
  one**. `durationMinutes` stays 5..300 here. Optional `activityId` uses the same field as the session
  API and is available on session reads, not in the daily total. The Flutter client should use
  `POST /api/Cardio` and `PUT /api/Cardio/{id}`.
* `DELETE /api/Cardio/today` clears today: it deletes every session of today.
* `GET /api/Cardio/history?from=&to=` is kept and now returns one row per session with the same
  fields as before (`id, date, durationMinutes, activityType, activityTypeId, distanceKm, calories`).
* `GET /api/Cardio/weekly` keeps its shape; each day's `durationMinutes` is the sum of that day's
  sessions.

`activityType` keeps the existing `CardioActivityType` enum: `1` Indoor, `2` Outdoor,
`3` Bodyweight (names or numbers accepted). The three types stay as they are; walking, running and
cycling are `activityId` values inside `outdoor`, which is what the `activityId` field is for.

### Weight

* `GET /api/weight?from=&to=` returns `[{id, weightKg, recordedAt, loggedAt}]`. `recordedAt` is
  the new name; `loggedAt` is kept for the old client.
* `PUT /api/weight/{id}` body `{weightKg}` and `DELETE /api/weight/{id}` - new endpoints. Editing
  or deleting the newest entry recalculates the profile weight, water goal, calorie goal and the
  active meal plan.
* `GET /api/Profile` already includes `targetWeightKg`.

### Blood pressure and blood sugar

Both surfaces already returned an `id` on every reading; the delete was the missing piece. The
two deletes are new and behave exactly like `DELETE /api/weight/{id}`, which the app already
uses.

* `GET /api/blood-pressure?from=&to=` (both optional, oldest first) returns
  `[{id, systolic, diastolic, pulse, measuredAt, note}]`. **Every row has `id`** (int).
* `GET /api/blood-pressure/latest` returns one reading in the same shape, or `data: null`.
* `GET /api/blood-sugar?from=&to=` returns `[{id, value, unit, context, measuredAt, note}]`,
  with `unit` as `mg/dL` or `mmol/L` and `context` as `fasting`, `afterMeal` or `random`.
  **Every row has `id`** (int).
* `GET /api/blood-sugar/latest` returns one reading in the same shape, or `data: null`.
* `DELETE /api/blood-pressure/{id}` and `DELETE /api/blood-sugar/{id}` - **new endpoints**.
  Auth is the same bearer token as the reads, and a reading can only be deleted by the user who
  owns it. The response is the weight delete's response, not a 204:

  ```json
  { "succeeded": true, "message": "تم حذف قراءة الضغط بنجاح", "error": null, "data": true }
  ```

  **200** with that body when the reading was deleted. **400** with
  `{"succeeded": false, "message": "حدث خطأ اثناء معالجة الطلب", "error": ["السجل غير موجود"], "data": false}`
  when the id does not exist **or belongs to another user** - the two cases are deliberately
  indistinguishable, the same way weight and medications answer. **401** with no body when the
  token is missing, invalid or expired.

  Deleting the same reading twice answers 400 the second time, because the row is gone. Nothing
  else is derived from a blood pressure or blood sugar reading, so no profile or goal is
  recalculated and **no migration is needed**: the two tables already exist and no column changed.

### Profile

`GET /api/Profile` now also returns `firstName`, `lastName`, `phoneNumber` and `dateOfBirth`.
`fullName` and `birthDate` are unchanged. The account stores one full name, so `firstName` is the
first word and `lastName` is the rest.

### Food and nutrition entries

* `GET /api/FoodSearch/foods?query=&category=&lang=` - every item now carries `nameAr`, and with
  `lang=ar` the `name` field returns the Arabic name (falling back to English) and the search
  matches Arabic names too.
* `POST /api/nutrition/entries` body `{foodId, grams, mealType, eatenAt?}` - new endpoint. Returns
  the saved row with `id`, macros computed from the food's per-100 g values, `mealType` and
  `mealTypeId`. Logging the same food in the same meal on the same day updates the existing row
  instead of failing.
* `GET /api/nutrition/entries?date=yyyy-MM-dd` - new endpoint, defaults to today (Egypt time).
* `DELETE /api/nutrition/entries/{id}` - new endpoint.

### Food log (the two surfaces, and which one to use)

There are two food surfaces and they store different rows:

| Surface | Table | What it is |
| --- | --- | --- |
| `GET/POST /api/food-log` | `FoodLogEntries` | A meal the user typed in by hand: name, grams, calories, meal. |
| `GET/POST /api/nutrition/entries`, `DELETE /api/nutrition/entries/{id}` | `MealLogs` | A food picked from the catalogue (`foodId`), with macros computed per 100 g. |

`DELETE /api/nutrition/entries/{id}` only deletes a catalogue row (`MealLogs`). A hand-typed row
(`FoodLogEntries`) had no delete at all: `DELETE /api/food-log` answered 405 and
`DELETE /api/food-log/{id}` answered 404, so the row stayed on the server after the user deleted
the meal in the app.

* `DELETE /api/food-log/{id}` - **new endpoint**. Deletes one hand-typed food log row and returns
  `data: true`. The row is matched on its id **and** the caller, so another user's row answers 400
  `السجل غير موجود` exactly like a row that does not exist. Deleting the same row twice answers
  400 the second time. `DELETE /api/food-log` (no id) stays **405** on purpose: there is no
  "delete all my food logs" operation.

**Which one should the client use?** Keep using the surface the row came from: rows created with
`POST /api/nutrition/entries` are deleted with `DELETE /api/nutrition/entries/{id}`, rows created
with `POST /api/food-log` are deleted with `DELETE /api/food-log/{id}`. The two ids are different
rows in different tables and are not interchangeable. Both deletes answer with the same envelope
and the same `data: true` shape, so the client can handle them the same way.

For **new** work prefer `/api/nutrition/entries`: it is the richer surface (catalogue food, macros
computed from the food's per-100 g values, `mealType`, `eatenAt`) and it already had a delete.
`/api/food-log` stays supported for a meal the user types by hand (name, grams, calories), and it
now has the delete it was missing.

### Medications and doses

Marking a dose as taken (`POST /api/medications/{id}/doses`) already worked, but nothing returned
that state, so the app could not show "taken today" when the user opened it on another device.
Two reads were added for it. Both are additive: no route was renamed and no field was removed.

* `GET /api/medications/{id}/doses?from=&to=` - **new endpoint**. The doses the user marked as
  taken for that medication, oldest first. `from` and `to` are `yyyy-MM-dd` and both ends are
  included, matched on the dose's own day. With neither parameter it returns **today's** doses
  (Cairo date), not the whole history. `data` is:

  ```json
  [ { "id": 12, "medicationId": 3, "date": "2026-12-12", "time": "08:00",
      "takenAt": "2026-12-12T06:02:11Z" } ]
  ```

  * `date` is the dose's day: the date the client sent when it marked the dose. `time` is the
    slot `HH:mm` from the medication's `times`. `takenAt` is when the dose was marked, UTC.
  * One row per medication, day and slot. Marking the same slot again does not add a second row;
    the POST returns success both times.
  * `from` later than `to` returns 400 with the envelope. A medication that is not the caller's
    returns 400 too (`succeeded: false`), the same as the other medication endpoints, so a
    medication of another user cannot be told apart from a missing one.

* `MedicationDto` gained `takenDoses`, and `GET /api/medications` accepts `?date=yyyy-MM-dd`:

  * `takenDoses` has the shape above and covers **one day**: the requested `date`, or **today in
    Cairo** when the parameter is not sent. It is `[]` when nothing was taken that day.
  * Both are additive. The existing fields, the route and the Angular dashboard's call without
    parameters are unchanged; the dashboard simply receives one more field.
  * `POST /api/medications` returns `takenDoses: []`, because a medication that was just created
    has no doses. `PUT /api/medications/{id}` returns today's doses, so a client that replaces its
    item with the response keeps the taken marks. `POST /api/medications/{id}/doses` returns the
    doses of **the date that was marked** (not necessarily today), which is the day that response
    is about.

* `DELETE /api/medications/{id}/doses/{doseId}` - **new endpoint**, the undo for a dose marked by
  mistake. `id` is the medication and `doseId` is the `id` of one row in `takenDoses`, so the
  client already has both from the card it is showing. It deletes that dose row and returns the
  medication in the same shape as `POST /api/medications/{id}/doses`, with `takenDoses` for **the
  day the deleted dose belonged to** (so the card can replace itself from the response).

  * A medication that is not the caller's answers 400 `الدواء غير موجود`; a dose id that is not
    that medication's answers 400 `الجرعة غير موجودة`. Both use the envelope, so another user's
    dose cannot be told apart from a missing one.
  * Deleting the same dose twice answers 400 the second time (the row is gone).
  * The route is nested on purpose: a dose id alone does not say which medication it belongs to,
    and the ownership check runs on the medication.

This change needs **no schema change**: `MedicationDoses` already exists, so no migration was
added and `docs/AddFlutterApiContract.sql` is unchanged.

### AI proxy

`/api/ai/**` forwards to the external AI service and returns its body unchanged, so those
responses are **not** wrapped in the envelope and their schemas are declared as free-form objects
in `swagger.json`. The AI service owns those shapes.

What the proxy does on every route:

* adds `X-API-Key` from the server settings. The key never leaves the server and the client never
  sends it.
* sets `X-User-Id` from the caller's JWT (`ClaimTypes.NameIdentifier`), and only on the routes
  marked *user log* below. The client cannot choose it.
* forwards the body as raw bytes with the client's own `Content-Type` (multipart boundary
  included) and `Content-Length`. A form is never parsed and rebuilt on our side.
* forwards the query string unchanged, so `?day=`, `?dry_run=`, `?q=` and friends reach the AI
  service exactly as the client sent them.
* returns the AI service's status code and body as they are, so its 400/422/503 arrive unwrapped.

#### Routes it covers

Every route below exists in the AI service; none of them is invented on our side.

| our route (under `/api/ai`) | upstream route | method | body | notes |
|---|---|---|---|---|
| `/v1/food/analyze` | `/v1/food/analyze` | POST | multipart | **new** |
| `/v1/food/recognize` | `/v1/food/recognize` | POST | multipart | **new** |
| `/v1/food/portion` | `/v1/food/portion` | POST | multipart | **new** |
| `/v1/catalog/dishes` | `/v1/catalog/dishes` | GET | - | **new** |
| `/v1/catalog/dishes/{dishId}` | `/v1/catalog/dishes/{dish_id}` | GET | - | **new**, `?grams=` |
| `/v1/water/target` | `/v1/water/target` | POST | JSON | **new** |
| `/v1/water/log` | `/v1/water/log` | POST | JSON | **new**, user log |
| `/v1/water/today` | `/v1/water/today` | GET | - | **new**, user log, `?day=` |
| `/v1/log/voice` | `/v1/log/voice` | POST | multipart | user log, `?day=` `?dry_run=` |
| `/v1/log/meal` | `/v1/log/meal` | POST | JSON | **new**, user log |
| `/v1/log/day` | `/v1/log/day` | GET | - | **new**, user log, `?day=` |
| `/v1/log/weight` | `/v1/log/weight` | POST | JSON | **new**, user log |
| `/v1/log/insights` | `/v1/log/insights` | POST | JSON | **new**, user log |
| `/v1/progress/forecast` | `/v1/progress/forecast` | POST | JSON | **new**, user log |
| `/v1/plan/targets` | `/v1/plan/targets` | POST | JSON | **new** |
| `/v1/plan/weekly` | `/v1/plan/weekly` | POST | JSON | **new** |
| `/v1/swaps` | `/v1/swaps` | POST | JSON | **new** |
| `/v1/voice/parse` | `/v1/voice/parse` | POST | JSON (text) | text in, no audio |
| `/v1/voice/status` | `/v1/voice/status` | GET | - | |
| `/v1/chat` | `/v1/chat` | POST | JSON | user log |
| `/v1/chat/welcome` | `/v1/chat/welcome` | POST | JSON | |
| `/v1/chat/topics` | `/v1/chat/topics` | GET | - | |
| `/v1/daily-plan` | `/v1/daily-plan` | POST | JSON | |
| `/v1/labs/read` | `/v1/labs/read` | POST | multipart | |
| `/v1/labs/read-text` | `/v1/labs/read-text` | POST | JSON | |
| `/v1/vitals/analyze` | `/v1/vitals/analyze` | POST | JSON | |
| `/v1/medicines/needs` | `/v1/medicines/needs` | GET | - | |
| `/v1/medicines/guide` | `/v1/medicines/guide` | POST | JSON | |
| `/v1/barcode/lookup` | `/v1/barcode/lookup` | POST | JSON | |
| `/v1/barcode/{barcode}` | `/v1/barcode/{barcode}` | GET | - | **new** |
| `/v1/meta/models` | `/v1/meta/models` | GET | - | **new** |
| `/food/predict` | `/food/predict` | POST | multipart | legacy shape |
| `/water/predict` | `/water/predict` | POST | JSON | legacy shape |

Not proxied on purpose: the AI service's own `/health` (its liveness probe, not a client API) and
its `/docs` (its Swagger UI).

#### Voice log: `POST /api/ai/v1/log/voice`

The multipart field that carries the clip is named **`audio`**, and `day` and `dry_run` are
**query parameters**, not form fields. That is how the AI service declares them, so send them in
the URL:

```
POST /api/ai/v1/log/voice?dry_run=true&day=2026-12-13
Authorization: Bearer <access token>
Content-Type: multipart/form-data; boundary=...

--boundary
Content-Disposition: form-data; name="audio"; filename="clip.m4a"
Content-Type: audio/mp4

<bytes>
--boundary--
```

* A `dry_run` sent as a **form field is ignored** by the AI service, and the entry is written.
  This is the one mistake to avoid: put `dry_run` in the query string.
* `dry_run=true` writes nothing and returns `logged: null` plus the transcription and the parsed
  entry, which is what the "I heard: half a plate of koshari, 278 kcal. Confirm?" screen needs.
* `dry_run=false` (the default) writes the meal or the water entry into the AI service's log for
  the caller's `X-User-Id` and returns it under `logged`.
* `parsed.needs_clarification` or `parsed.action == "unknown"` also returns `logged: null` without
  writing, with `dry_run` false: there was nothing to write.
* Accepted audio: wav, mp3, m4a, ogg, webm, up to 10 MB. The service reads the container from the
  bytes, so a wrong `Content-Type` still works. Bigger than 10 MB answers 413; a clip it cannot
  decode answers 400; ASR not configured on the host answers 503.
* A clip is transcribed by the AI service; it can take a few seconds. Our proxy's own timeout is
  180 s, so a slow clip is not cut off by us.

Example response for `?dry_run=true` with a 2.4 s clip saying "اكلت نص طبق كشري":

```json
{
  "transcription": {
    "text": "اكلت نص طبق كشري",
    "backend": "faster_whisper",
    "model": "openai/whisper-small",
    "language": "ar",
    "audio_seconds": 2.4
  },
  "parsed": {
    "action": "meal",
    "dish_id": "koshari",
    "dish_name": "Koshari",
    "grams": 250.0,
    "ml": null,
    "quantity_source": "spoken",
    "quantity_basis": "قال: نص طبق",
    "quantity_is_estimate": false,
    "confidence": 0.85,
    "needs_clarification": false,
    "message_ar": "سجلت كشري 250 جرام.",
    "message_en": "Logged Koshari, 250 g.",
    "matched": ["koshari", "نص طبق"],
    "nutrition": {"grams": 250.0, "kcal": 277.5, "protein_g": 11.2, "carbs_g": 47.5,
                   "fat_g": 5.5, "fiber_g": 6.2, "sugar_g": 5.0, "sodium_mg": 650.0},
    "items": [{"dish_id": "koshari", "dish_name": "Koshari", "dish_name_ar": "كشري",
               "grams": 250.0, "quantity_source": "spoken", "quantity_basis": "قال: نص طبق",
               "quantity_is_estimate": false, "nutrition": {"grams": 250.0, "kcal": 277.5,
               "protein_g": 11.2, "carbs_g": 47.5, "fat_g": 5.5, "fiber_g": 6.2,
               "sugar_g": 5.0, "sodium_mg": 650.0}}],
    "totals": {"grams": 250.0, "kcal": 277.5, "protein_g": 11.2, "carbs_g": 47.5,
               "fat_g": 5.5, "fiber_g": 6.2, "sugar_g": 5.0, "sodium_mg": 650.0}
  },
  "logged": null
}
```

`parsed` is the AI service's real output for that sentence. `transcription` comes from whatever
ASR backend the host runs, so `backend` and `model` vary with its configuration. With
`dry_run=false` the same body comes back with `logged` filled in:

```json
"logged": {"type": "meal", "entry": {...}, "entries": [{...}],
           "day_totals": {"kcal": 277.5, "protein_g": 11.2, "water_ml": 0, "meals": 1, "day": "2026-12-13"}}
```

A water sentence returns `"logged": {"type": "water", "ml": 500, "day_total_ml": 1500}`. One
sentence can name several foods; every one of them is in `parsed.items` and in `logged.entries`.

#### Chat: the `today` object is not part of the AI service's contract

`POST /api/ai/v1/chat` accepts `message`, `lang`, `profile`, `include_log_context` and `history`.
It has **no** `today` field: the AI service ignores unknown fields instead of rejecting them, so a
`today` object is dropped on arrival and cannot change the reply. Our proxy does not read the chat
body at all (it forwards the bytes), so nothing is lost on this side. Sending `today` is harmless
but has no effect.

The chat reads the caller's day from the AI service's **own** log, keyed by the `X-User-Id` our
proxy sets from the JWT, when `include_log_context` is true. For the coach to see the user's day,
the entries have to be in that log: write them through `/api/ai/v1/water/log`, `/api/ai/v1/log/meal`
or `/api/ai/v1/log/voice`. Rows in the app's own Azure SQL tables are not visible to it.

For a personal water number the request needs `profile` with at least `weight_kg` (and
`age_years`, `sex`); without it the answer is the general reference figure (about 2.0 to 2.5 L of
total water a day), which is the "generic target" the Flutter team saw. With `profile` the reply
is built from the AI service's water model and `grounding.water_target` carries the number.

```json
{"message": "المية بتاعتي كام؟", "include_log_context": true,
 "profile": {"weight_kg": 82, "age_years": 22, "sex": "male"}}
```

#### Food routes

All three take `multipart/form-data` and the photo field is named **`image`** (JPG, PNG or WebP,
max 12 MB).

| route | fields | returns |
|---|---|---|
| `/v1/food/analyze` | `image` (required), `dish_id`, `grams`, `portion_multiplier` (0.25-4), `plate_diameter_cm` (10-60), `top_k` (1-5, default 3) | the full analysis: `status`, `dish`, `confidence`, `portion`, `nutrition`, `health`, `warnings`, `swaps`, `candidates`, `provenance` |
| `/v1/food/recognize` | `image` (required), `top_k` (1-10, default 5) | `candidates` and `model` only, no nutrition: the cheap call for the camera screen |
| `/v1/food/portion` | `dish_id` (required), `grams`, `portion_multiplier`, `plate_diameter_cm` | `dish_id`, `grams`, `method`, `confidence`, `note`, `nutrition` |

`status` is what the app branches on: `ok`, `unsure`, `ambiguous`, `not_food` or `corrected`.
The last three mean "ask the user to pick or retake" and come with `confirmation_ar` /
`confirmation_en`. A photo endpoint answers 503 when the host has no vision model loaded, and 422
for a `dish_id` that is not in the catalog.

#### Water target and weekly plan

`POST /api/ai/v1/water/target` takes `weight_kg` and `age_years` (both required) plus optional
`sex`, `height_cm`, `activity_minutes`, `activity_intensity`, `steps`, `temperature_c`,
`humidity_pct`, `altitude_m`, `pregnant`, `lactating`, `high_protein`, `high_fiber`,
`kidney_disease`, `heart_failure`, `recent_intake_l_per_day`, `urine_color`. It returns
`drinking_water_l`, `total_water_l`, `range_l`, `components[]`, `assumptions`, `cautions`,
`adherence`, `references` and `status` (`ok` or `consult_clinician`).

`POST /api/ai/v1/plan/weekly` takes the `/v1/plan/targets` fields (`weight_kg`, `height_cm`,
`age_years` required; `sex`, `activity_level`, `goal`) plus `days` (1-14), `pattern`
(`standard` or `ramadan`), `vegetarian`, `avoid_fried`, `no_dairy`, `dislikes[]`, `budget` and
`seed`, and returns the plan with its targets.

#### No database change

The proxy stores nothing: every row it writes lands in the AI service's own store. These routes
add no table and no column on our side, so **no migration** was added and
`docs/AddFlutterApiContract.sql` is unchanged.

## Behaviour changes to be aware of

1. `POST /api/Water` returns the created row plus the summary instead of only the summary.
2. Automatic validation errors now return the envelope instead of `{"errors": {...}}`.
3. `POST /api/Auth/login`, `verify-registration-otp` and `google-login` return two extra fields.
4. Cardio is stored per session. `GET /api/Cardio/today` is a total over today's sessions,
   `PUT /api/Cardio/today` replaces today's sessions with one, and `GET /api/Cardio/history`
   returns one row per session instead of one per day.
5. `MedicationDto` carries `takenDoses` (today's doses unless a date is asked for), and
   `GET /api/medications` takes an optional `date`. Existing clients keep working: the field is
   new and the parameter is optional.
6. `POST /api/Auth/google-login` accepts ID tokens from more than one Google client ID. The
   request and the response are unchanged; this only widens which tokens are accepted, so the
   Angular login keeps working exactly as before.
7. The AI proxy now covers every route the AI service exposes: the three food analysis routes,
   water target/log/today, the log and progress routes, plan targets/weekly/swaps, the dish
   catalog, barcode by code and meta models. The routes that were already there are untouched,
   and nothing was renamed or removed.

Nothing was renamed or removed, no route was changed, and JWT bearer auth is untouched.

## Regenerating `docs/swagger.json`

```bash
# once per machine (the tool is not in the repo manifest)
dotnet tool install --global Swashbuckle.AspNetCore.Cli --version 6.6.2

dotnet build
ConnectionStrings__DefaultConnection="Server=.;Database=x;Trusted_Connection=True" \
JwtSettings__Key="design-time-only-key-0123456789abcdef0123456789abcdef" \
JwtSettings__Issuer="HealthyPlatform" JwtSettings__Audience="HealthyPlatform" \
dotnet swagger tofile --output docs/swagger.json \
  HealthyPlatform.WebAPI/bin/Debug/net8.0/HealthyPlatform.WebAPI.dll v1
```

Running the app and reading `/swagger/v1/swagger.json` produces the same file.

(The app itself reads the real connection string and JWT settings from App Service configuration;
they are only needed so the host can be built at design time.)

## Database

Apply it **before** the new code goes live: the new columns and the `RefreshTokens` table are
needed at runtime (login writes to `RefreshTokens`, and every cardio write now writes
`CardioLogs.PerformedAt`). The idempotent script is committed as
`docs/AddFlutterApiContract.sql` and can be run as-is in the Azure Portal query editor on
`HealthyPlatformDb`, or with `dotnet ef database update`.

Two migrations:

1. `AddFlutterApiContract` - adds `SleepLogs.Note`, `MealLogs.EatenAt`, `FoodItems.NameAr`
   (plus Arabic names for the 13 seeded foods), `CardioLogs.ActivityType`,
   `CardioLogs.DistanceKm`, `CardioLogs.Calories`, and the `RefreshTokens` table. It is additive:
   no column is dropped or renamed.
2. `AddCardioSessions` - turns `CardioLogs` into one row per session. It adds
   `CardioLogs.PerformedAt` (UTC), drops the unique index on `(UserId, Date)` so a day can hold
   several sessions, and adds an index on `(UserId, PerformedAt)`.
3. `AddCardioSessionDetails` - adds `CardioLogs.ActivityId` (`nvarchar(50)`), `CardioLogs.Met`
   (`float`) and `CardioLogs.WeightKg` (`decimal(5,2)`), all nullable. Additive: no row is
   touched, existing sessions simply have `null` for the three fields until the client sends them.

**What happens to existing cardio rows.** Nothing is deleted or merged. Every existing row stays
exactly one cardio session and keeps its date and its minutes, distance and calories; it only
gains `PerformedAt`, set to 12:00 UTC on its own `Date` (14:00 or 15:00 in Cairo), so the Cairo
date of the row does not change and it lands in the same day, week and dashboard column as
before. Rows that never had an activity type keep `ActivityType = null`, and the API returns
`activityType: null` for them.

`docs/AddFlutterApiContract.sql` is the idempotent script for **all three** migrations (it is the
full `dotnet ef migrations script --idempotent` output), so one run on `HealthyPlatformDb` brings
the database up to date.

**The medication dose read change needs no database work.** `MedicationDoses` already existed with
the index on `(MedicationId, Date, Time)` these reads use, so no migration was added and the SQL
script above is unchanged (`dotnet ef migrations has-pending-model-changes` reports no changes).

**The second round (food-log delete, dose undo, change-password) needs no database work either.**
Both deletes remove rows from tables that already exist, and the change-password fix only rewrites
`AspNetUsers.PasswordHash` through Identity. No migration was added, and
`docs/AddFlutterApiContract.sql` is unchanged.
