using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using MAOToolkit.Utilities;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace MAOToolkit.Extensions;

public static class HtmlHelperExtensions
{
    /// <summary>
    /// Insert Meta Keywords
    /// </summary>
    public static IHtmlContent MetaKeywords(this IHtmlHelper htmlHelper, string? keywords)
    {
        if (String.IsNullOrEmpty(keywords))
            return HtmlString.Empty;
        return new HtmlString($"<meta name=\"keywords\" content=\"{htmlHelper.Encode(keywords)}\" />");
    }

    /// <summary>
    /// Insert Meta Description
    /// </summary>
    public static IHtmlContent MetaDescription(this IHtmlHelper htmlHelper, string? description)
    {
        if (String.IsNullOrEmpty(description))
            return HtmlString.Empty;
        return new HtmlString($"<meta name=\"description\" content=\"{htmlHelper.Encode(description)}\" />");
    }

    /// <summary>
    /// Insert Canonical meta tag.
    /// </summary>
    public static IHtmlContent LinkCanonical(this IHtmlHelper htmlHelper, string? canonical)
    {
        if (String.IsNullOrEmpty(canonical))
            return HtmlString.Empty;
        return new HtmlString($"<link rel=\"canonical\" href=\"{htmlHelper.Encode(canonical)}\" />");
    }

    /// <summary>
    /// Insert Description for property from ModelMetadata.
    /// </summary>
    public static IHtmlContent DescriptionFor<TModel, TValue>(this IHtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression)
    {
        var modelExplorer = htmlHelper.ViewContext.HttpContext.RequestServices
            .GetRequiredService<ModelExpressionProvider>()
            .CreateModelExpression(htmlHelper.ViewData, expression);
        
        string? description = modelExplorer.Metadata.Description;

        return new HtmlString(description);
    }

    /// <summary>
    /// Insert question mark with description for property from ModelMetadata.
    /// </summary>
    public static IHtmlContent HintFor<TModel, TValue>(
        this IHtmlHelper<TModel> htmlHelper,
        Expression<Func<TModel, TValue>> expression)
    {
        ArgumentNullException.ThrowIfNull(htmlHelper);
        ArgumentNullException.ThrowIfNull(expression);

        var modelExplorer = htmlHelper.ViewContext.HttpContext.RequestServices
            .GetRequiredService<ModelExpressionProvider>()
            .CreateModelExpression(htmlHelper.ViewData, expression);
        
        string? description = modelExplorer.Metadata.Description;

        return !String.IsNullOrEmpty(description)
            ? new HtmlString($"<span class=\"bi bi-question-circle-fill text-muted\" style=\"cursor:pointer\" data-bs-toggle=\"tooltip\" title=\"{htmlHelper.Encode(description)}\" tabindex=\"0\"></span>")
            : HtmlString.Empty;
    }
    
    /// <summary>
    /// Insert question mark with description for property from ModelMetadata.
    /// </summary>
    public static IHtmlContent HintFor<TModelItem, TValue>(
        this IHtmlHelper<IEnumerable<TModelItem>> htmlHelper,
        Expression<Func<TModelItem, TValue>> expression)
    {
        ArgumentNullException.ThrowIfNull(htmlHelper);
        ArgumentNullException.ThrowIfNull(expression);

        var viewData = new ViewDataDictionary<TModelItem>(
            htmlHelper.MetadataProvider,
            htmlHelper.ViewData.ModelState);

        var modelExplorer = htmlHelper.ViewContext.HttpContext.RequestServices
            .GetRequiredService<ModelExpressionProvider>()
            .CreateModelExpression(viewData, expression);

        string? description = modelExplorer.Metadata.Description;

        return !String.IsNullOrEmpty(description)
            ? new HtmlString($"<span class=\"bi bi-question-circle-fill text-muted\" style=\"cursor:pointer\" data-bs-toggle=\"tooltip\" title=\"{htmlHelper.Encode(description)}\" tabindex=\"0\"></span>")
            : HtmlString.Empty;
    }
        
    /// <summary>
    /// Insert SortLink for property from ModelMetadata.
    /// </summary>
    public static IHtmlContent SortLinkFor<TModelItem, TValue>(
        this IHtmlHelper<IEnumerable<TModelItem>> htmlHelper,
        Expression<Func<TModelItem, TValue>> expression,
        string? title = null)
    {
        string name = !String.IsNullOrEmpty(title) ? title : TextHelpers.GetDisplayName(expression);
        string propertyPath = TextHelpers.GetPropertyPath(expression);
        
        var orderBy = htmlHelper.ViewContext.HttpContext.Request.Query["orderBy"];
        string linkOrderBy = orderBy == propertyPath ? propertyPath + "_desc" : propertyPath;
        
        var result = new StringBuilder();
        result.Append(htmlHelper.ActionLink(name, htmlHelper.ViewContext.RouteData.Values["action"]?.ToString(), htmlHelper.ViewContext.HttpContext.Request.Query.ToRouteValues(new { orderBy = linkOrderBy })).GetString());
        result.Append("&nbsp;");
        if (orderBy == propertyPath)
        {
            result.Append("<i class=\"bi bi-sort-up-alt\"></i>");
        }
        if (orderBy == propertyPath + "_desc")
        {
            result.Append("<i class=\"bi bi-sort-down\"></i>");
        }
        
        return new HtmlString(result.ToString());
    }

    /// <summary>
    /// Insert Prompt for property from DisplayAttribute.
    /// </summary>
    public static IHtmlContent PromptFor<TModel, TValue>(this IHtmlHelper<TModel> htmlHelper, Expression<Func<TModel, TValue>> expression)
    {
        if (expression.Body is not MemberExpression memberExpression)
            throw new InvalidOperationException("Expression must be a member expression");

        var displayAttr = typeof(TModel).GetProperty(memberExpression.Member.Name)?.GetCustomAttribute<DisplayAttribute>();
        return displayAttr is not null
            ? new HtmlString(htmlHelper.Encode(displayAttr.GetPrompt()))
            : HtmlString.Empty;
    }

    /// <summary>
    /// Creates select list items for an enum.
    /// </summary>
    public static IEnumerable<SelectListItem> GetEnumSelectList<TEnum>(this IHtmlHelper html, string selectedValue) where TEnum : struct
    {
        var selectList = html.GetEnumSelectList<TEnum>().ToList();

        foreach (var item in selectList)
        {
            if (item.Value == selectedValue)
            {
                item.Selected = true;   
            }
        }

        return selectList;
    }
}
