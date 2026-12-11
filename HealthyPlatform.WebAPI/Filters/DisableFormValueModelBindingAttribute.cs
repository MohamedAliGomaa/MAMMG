using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HealthyPlatform.WebAPI.Filters
{
    // بدون الفلتر ده، MVC بيقرأ الفورم (multipart) وهو بيبني الـ value providers قبل ما الـ action يتنفذ،
    // فالـ Request.Body بيوصل فاضي للبروكسي. الفلتر بيشيل قراءة الفورم خالص عشان البودي يتبعت زي ما هو.
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class DisableFormValueModelBindingAttribute : Attribute, IResourceFilter
    {
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            var factories = context.ValueProviderFactories;
            factories.RemoveType<FormValueProviderFactory>();
            factories.RemoveType<FormFileValueProviderFactory>();
            factories.RemoveType<JQueryFormValueProviderFactory>();
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
        }
    }
}
