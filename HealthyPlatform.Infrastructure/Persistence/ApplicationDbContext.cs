using HealthyPlatform.Domain.Entities;
using HealthyPlatform.Domain.Entities.Auth;
using HealthyPlatform.Domain.Entities.CardioLog;
using HealthyPlatform.Domain.Entities.Medical;
using HealthyPlatform.Domain.Entities.Notification;
using HealthyPlatform.Domain.Entities.Sleep;
using HealthyPlatform.Domain.Entities.Water;
using HealthyPlatform.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options) 
        {

        }

        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<WeightLog> WeightLogs => Set<WeightLog>();
        public DbSet<FoodItem> FoodItems => Set<FoodItem>();
        public DbSet<MealPlan> MealPlans => Set<MealPlan>();    
        public DbSet<MealPlanItem> MealPlanItems => Set<MealPlanItem>();
        public DbSet<WaterLog> WaterLogs => Set<WaterLog>();    
        public DbSet<SleepLog> SleepLogs => Set<SleepLog>();
        public DbSet<CardioLog> CardioLogs => Set<CardioLog>();
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<PendingRegistration> PendingRegistrations => Set<PendingRegistration>();

        // جدول سجل الأكل اليومي (الأصناف اللي المستخدم علّم عليها "تم الأكل")
        public DbSet<MealLog> MealLogs { get; set; }

        // جداول الجزء الطبي: الضغط والسكر والتاريخ المرضي والأدوية
        public DbSet<BloodPressureLog> BloodPressureLogs => Set<BloodPressureLog>();
        public DbSet<BloodSugarLog> BloodSugarLogs => Set<BloodSugarLog>();
        public DbSet<MedicalHistory> MedicalHistories => Set<MedicalHistory>();
        public DbSet<Medication> Medications => Set<Medication>();
        public DbSet<MedicationDose> MedicationDoses => Set<MedicationDose>();

        // جدول سجل الأكل اللي المستخدم بيسجله بنفسه (من بره الخطة)
        public DbSet<FoodLogEntry> FoodLogEntries => Set<FoodLogEntry>();

        // توكنات تجديد الجلسة (refresh tokens)
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure UserProfile Entity
            builder.Entity<UserProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.HeighCm).HasPrecision(5, 2);
                entity.Property(e => e.TargetWeighKg).HasPrecision(5, 2);
                entity.Property(e => e.CurrentWeightKg).HasPrecision(5,2);
                entity.HasIndex(e => e.UserId).IsUnique(); // 1-to-1 relationship with User

            });

            builder.Entity<RefreshToken>(e =>
            {
                e.Property(t => t.UserId).HasMaxLength(450).IsRequired();
                e.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
                e.Property(t => t.ReplacedByTokenHash).HasMaxLength(64);

                // التوكن الواحد بيترجع مرة واحدة بس
                e.HasIndex(t => t.TokenHash).IsUnique();

                // Index بيسرع إلغاء كل توكنات مستخدم وقت حذف الحساب
                e.HasIndex(t => new { t.UserId, t.ExpiresAt });
            });

            builder.Entity<SleepLog>(e =>
            {
                // طول محدد لـ UserId عشان نقدر نعمله Index
                e.Property(s => s.UserId).HasMaxLength(450).IsRequired();

                // التاريخ بيتخزن كتاريخ بس من غير ساعة
                e.Property(s => s.SleepDate).HasColumnType("date");

                // ملاحظات النوم: بحد أقصى 500 حرف
                e.Property(s => s.Note).HasMaxLength(500);

                // قاعدة: سجل واحد لكل مستخدم في كل يوم
                // لو حد حاول يسجل يوم موجود الداتابيز نفسها هترفض
                e.HasIndex(s => new { s.UserId, s.SleepDate }).IsUnique();
            });


            builder.Entity<FoodItem>().HasData(
                new FoodItem { Id = 1, Name = "Rice", Category = "Lunch", NameAr = "أرز", CaloriesPer100g = 130, ProteinPer100g = 2.7, CarbsPer100g = 28, FatPer100g = 0.3, MinGrams = 100, MaxGrams = 350 },
                new FoodItem { Id = 2, Name = "Chicken", Category = "Lunch", NameAr = "فراخ", CaloriesPer100g = 165, ProteinPer100g = 31, CarbsPer100g = 0, FatPer100g = 3.6, MinGrams = 100, MaxGrams = 300 },
                new FoodItem { Id = 3, Name = "Eggs", Category = "Breakfast", NameAr = "بيض", CaloriesPer100g = 155, ProteinPer100g = 13, CarbsPer100g = 1.1, FatPer100g = 11, MinGrams = 50, MaxGrams = 250 },
                new FoodItem { Id = 4, Name = "Bread", Category = "Breakfast", NameAr = "عيش", CaloriesPer100g = 265, ProteinPer100g = 9, CarbsPer100g = 49, FatPer100g = 3.2, MinGrams = 30, MaxGrams = 150 },
                new FoodItem { Id = 5, Name = "Beans", Category = "Breakfast", NameAr = "فول", CaloriesPer100g = 110, ProteinPer100g = 7.6, CarbsPer100g = 19.7, FatPer100g = 0.4, MinGrams = 100, MaxGrams = 400 },
                new FoodItem { Id = 6, Name = "Cheese", Category = "Breakfast", NameAr = "جبنة", CaloriesPer100g = 264, ProteinPer100g = 14, CarbsPer100g = 4, FatPer100g = 21, MinGrams = 20, MaxGrams = 100 },
                new FoodItem { Id = 7, Name = "Yogurt", Category = "Breakfast", NameAr = "زبادي", CaloriesPer100g = 61, ProteinPer100g = 3.5, CarbsPer100g = 4.7, FatPer100g = 3.3, MinGrams = 100, MaxGrams = 400 },
                new FoodItem { Id = 8, Name = "Oats", Category = "Breakfast", NameAr = "شوفان", CaloriesPer100g = 389, ProteinPer100g = 16.9, CarbsPer100g = 66, FatPer100g = 6.9, MinGrams = 30, MaxGrams = 100 },
                new FoodItem { Id = 9, Name = "Fish", Category = "Dinner", NameAr = "سمك", CaloriesPer100g = 130, ProteinPer100g = 22, CarbsPer100g = 0, FatPer100g = 4.5, MinGrams = 100, MaxGrams = 300 },
                new FoodItem { Id = 10, Name = "Potato", Category = "Lunch", NameAr = "بطاطس", CaloriesPer100g = 87, ProteinPer100g = 1.9, CarbsPer100g = 20, FatPer100g = 0.1, MinGrams = 100, MaxGrams = 400 },
                new FoodItem { Id = 11, Name = "Vegetables", Category = "Dinner", NameAr = "خضار", CaloriesPer100g = 25, ProteinPer100g = 1.5, CarbsPer100g = 5, FatPer100g = 0.2, MinGrams = 100, MaxGrams = 400 },
                new FoodItem { Id = 12, Name = "Bananas", Category = "Snack", NameAr = "موز", CaloriesPer100g = 89, ProteinPer100g = 1.1, CarbsPer100g = 22.8, FatPer100g = 0.3, MinGrams = 50, MaxGrams = 250 },
                new FoodItem { Id = 13, Name = "Apple", Category = "Snack", NameAr = "تفاح", CaloriesPer100g = 52, ProteinPer100g = 0.3, CarbsPer100g = 14, FatPer100g = 0.2, MinGrams = 80, MaxGrams = 300 }
            );


            builder.Entity<WeightLog>()
           .Property(w => w.WeightKg)
           .HasPrecision(5, 2);


            // الاسم مطلوب وبحد أقصى 100 حرف
            builder.Entity<FoodItem>(e =>
            {
                e.Property(f => f.Name).HasMaxLength(100).IsRequired();

                // الاسم العربي اختياري وبحد أقصى 100 حرف
                e.Property(f => f.NameAr).HasMaxLength(100);
            });

            builder.Entity<MealPlan>(e =>
            {

                e.Property(p => p.UserId).HasMaxLength(450).IsRequired();

                // Index بيسرع البحث عن الخطة النشطة لمستخدم معين
                e.HasIndex(p => new { p.UserId, p.IsActive });

                // لو اتمسحت الخطة بتتمسح أصنافها معاها
                e.HasMany(p => p.Items)
                .WithOne(i => i.MealPlan)
                .HasForeignKey(i => i.MealPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            });

            builder.Entity<MealPlanItem>(e =>
            {
                // مينفعش تمسح أكلة لسه مستخدمة في خطة
                e.HasOne(i => i.FoodItem)
                 .WithMany()
                 .HasForeignKey(i => i.FoodItemId)
                 .OnDelete(DeleteBehavior.Restrict);
            });


            builder.Entity<WaterLog>(e =>
            {
                // طول محدد لـ UserId عشان نقدر نعمله Index
                e.Property(w => w.UserId).HasMaxLength(450).IsRequired();

                // Index بيسرع البحث عن مياه مستخدم في يوم أو أسبوع
                e.HasIndex(w => new { w.UserId, w.LoggedAt });

            });


            builder.Entity<CardioLog>(e =>
            {
                // طول محدد لـ UserId عشان نقدر نعمله Index
                e.Property(c => c.UserId).HasMaxLength(450).IsRequired();

                // التاريخ بيتخزن كتاريخ بس من غير ساعة
                e.Property(c => c.Date).HasColumnType("date");

                // قاعدة: جلسة كارديو لكل صف، والمستخدم ممكن يسجل أكتر من جلسة في نفس اليوم
                // فمفيش Index فريد على (UserId, Date) زي الأول - اليوم بيتجمع من جلساته
                e.HasIndex(c => new { c.UserId, c.Date });

                // وقت الجلسة UTC، وIndex بيسرع جلب جلسات مستخدم في فترة (GET /api/Cardio?from=&to=)
                e.HasIndex(c => new { c.UserId, c.PerformedAt });

                // نوع النشاط بيتخزن كرقم (1 Indoor, 2 Outdoor, 3 Bodyweight)
                e.Property(c => c.ActivityType).HasConversion<int>();

                // النشاط بالتفصيل من كتالوج التطبيق (walking / running / ...) بحد أقصى 50 حرف
                e.Property(c => c.ActivityId).HasMaxLength(50);

                // الوزن اللي السعرات اتحسبت بيه، بنفس دقة باقي أوزان المشروع
                e.Property(c => c.WeightKg).HasPrecision(5, 2);

            });


            builder.Entity<Notification>(e =>
            {
                // Index بيسرع عدّ الإشعارات غير المقروءة
                e.HasIndex(n => new { n.UserId, n.IsRead });

                e.Property(n => n.DedupeKey).HasMaxLength(200);

                // مفتاح منع التكرار: إشعار واحد بس لكل مستخدم بنفس المفتاح
                // (Index مفلتر عشان الإشعارات اللي ملهاش مفتاح تفضل null ومتتعارضش)
                e.HasIndex(n => new { n.UserId, n.DedupeKey })
                 .IsUnique()
                 .HasFilter("[DedupeKey] IS NOT NULL");
            });


            builder.Entity<MealLog>(e =>
            {
                // طول محدد لـ UserId عشان نقدر نعمله Index
                e.Property(m => m.UserId).HasMaxLength(450).IsRequired();

                // التاريخ بيتخزن كتاريخ بس من غير ساعة
                e.Property(m => m.Date).HasColumnType("date");

                // قاعدة: الصنف ده في الوجبة دي ميتسجلش مرتين في نفس اليوم لنفس المستخدم
                // ده اللي بيخلي دوسة "تم الأكل" مرتين مبتعملش سجلين
                // وبيسرّع كمان جلب سجلات مستخدم في يوم أو أسبوع
                e.HasIndex(m => new { m.UserId, m.Date, m.MealType, m.FoodItemId }).IsUnique();

                // مينفعش تمسح أكلة لسه ليها سجلات أكل (حماية، زي MealPlanItem)
                e.HasOne(m => m.FoodItem)
                 .WithMany()
                 .HasForeignKey(m => m.FoodItemId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== الجزء الطبي =====

            builder.Entity<BloodPressureLog>(e =>
            {
                e.Property(b => b.UserId).HasMaxLength(450).IsRequired();
                e.Property(b => b.Note).HasMaxLength(500);

                // Index بيسرع قراءات مستخدم في فترة معينة (وشاشة النهاردة)
                e.HasIndex(b => new { b.UserId, b.MeasuredAt });

                // لو المستخدم اتمسح، قراءاته بتتمسح معاه
                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(b => b.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BloodSugarLog>(e =>
            {
                e.Property(b => b.UserId).HasMaxLength(450).IsRequired();
                e.Property(b => b.Note).HasMaxLength(500);
                e.Property(b => b.Value).HasPrecision(10, 2);

                e.HasIndex(b => new { b.UserId, b.MeasuredAt });

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(b => b.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<MedicalHistory>(e =>
            {
                e.Property(h => h.UserId).HasMaxLength(450).IsRequired();

                // قاعدة: صف واحد لكل مستخدم
                e.HasIndex(h => h.UserId).IsUnique();

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(h => h.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Medication>(e =>
            {
                e.Property(m => m.UserId).HasMaxLength(450).IsRequired();
                e.Property(m => m.Name).HasMaxLength(150).IsRequired();
                e.Property(m => m.Dose).HasMaxLength(100).IsRequired();
                e.Property(m => m.Note).HasMaxLength(500);

                e.HasIndex(m => m.UserId);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(m => m.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                // لو الدواء اتمسح، جرعاته بتتمسح معاه
                e.HasMany(m => m.Doses)
                 .WithOne(d => d.Medication)
                 .HasForeignKey(d => d.MedicationId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<MedicationDose>(e =>
            {
                // التاريخ بيتخزن كتاريخ بس من غير ساعة
                e.Property(d => d.Date).HasColumnType("date");
                e.Property(d => d.Time).HasMaxLength(5).IsRequired();

                // قاعدة: جرعة واحدة لكل دواء في كل يوم وموعد
                // (وبيسرّع كمان جلب جرعات دواء في يوم)
                e.HasIndex(d => new { d.MedicationId, d.Date, d.Time }).IsUnique();
            });

            builder.Entity<FoodLogEntry>(e =>
            {
                e.Property(f => f.UserId).HasMaxLength(450).IsRequired();
                e.Property(f => f.Meal).HasMaxLength(20).IsRequired();
                e.Property(f => f.Name).HasMaxLength(150).IsRequired();

                // التاريخ بيتخزن كتاريخ بس من غير ساعة
                e.Property(f => f.Date).HasColumnType("date");

                // Index بيسرع جلب سجل مستخدم في يوم أو أسبوع
                e.HasIndex(f => new { f.UserId, f.Date });

                // مينفعش تمسح أكلة لسه ليها سجلات (زي MealLog)
                e.HasOne(f => f.FoodItem)
                 .WithMany()
                 .HasForeignKey(f => f.FoodId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(f => f.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

        }


       



    }
}
