using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace RentEquipment.UI.TagHelpers
{
    [HtmlTargetElement("pager")]
    public class PagerTagHelper : TagHelper
    {
        private readonly LinkGenerator _linkGenerator;

        public PagerTagHelper(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }

        [HtmlAttributeName("current-page")]
        public int CurrentPage { get; set; } = 1;

        [HtmlAttributeName("total-pages")]
        public int TotalPages { get; set; } = 1;

        [HtmlAttributeName("category")]
        public string? Category { get; set; }

        [HtmlAttributeName("admin")]
        public bool Admin { get; set; }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public override void Process(
            TagHelperContext context,
            TagHelperOutput output)
        {
            output.TagName = "nav";
            output.Attributes.SetAttribute(
                "aria-label", "Навигация по страницам");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");
            ul.AddCssClass("justify-content-center");
            ul.AddCssClass("mt-4");

            if (TotalPages <= 1)
            {
                output.Content.SetHtmlContent(ul);
                return;
            }

            CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);

            AddPage(ul, "«", CurrentPage - 1,
                CurrentPage == 1, false);

            for (int page = 1; page <= TotalPages; page++)
            {
                AddPage(
                    ul,
                    page.ToString(),
                    page,
                    false,
                    page == CurrentPage);
            }

            AddPage(ul, "»", CurrentPage + 1,
                CurrentPage == TotalPages, false);

            output.Content.SetHtmlContent(ul);
        }

        private void AddPage(
            TagBuilder ul,
            string text,
            int page,
            bool disabled,
            bool active)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");

            if (disabled)
                li.AddCssClass("disabled");

            if (active)
                li.AddCssClass("active");

            var link = new TagBuilder("a");
            link.AddCssClass("page-link");
            link.InnerHtml.Append(text);

            if (!disabled)
            {
                string? url;

                if (Admin)
                {
                    url = _linkGenerator.GetPathByPage(
                        ViewContext.HttpContext,
                        page: "/Index",
                        values: new
                        {
                            area = "Admin",
                            pageNo = page
                        });
                }
                else
                {
                    url = _linkGenerator.GetPathByAction(
                        ViewContext.HttpContext,
                        action: "Index",
                        controller: "Product",
                        values: new
                        {
                            category = Category,
                            pageNo = page
                        });
                }

                link.Attributes["href"] = url ?? "#";
            }
            else
            {
                link.Attributes["href"] = "#";
                link.Attributes["tabindex"] = "-1";
                link.Attributes["aria-disabled"] = "true";
            }

            li.InnerHtml.AppendHtml(link);
            ul.InnerHtml.AppendHtml(li);
        }
    }
}