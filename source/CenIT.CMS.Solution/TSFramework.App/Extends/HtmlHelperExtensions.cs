using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using TSFramework.App.Processors;

namespace TSFramework.App.Extends
{
    public enum ScriptPosition
    {
        HeadEnd,
        BodyStart,
        BodyInside,
        BodyEnd
    }

    public static class HtmlHelperExtensions
    {
        public static MvcHtmlString ImageFor<TModel, TProperty>(this HtmlHelper<TModel> helper,
            Expression<Func<TModel, TProperty>> expression, string url, string altText, string accept,
            object htmlAttributes = null)
        {
            accept = string.IsNullOrEmpty(accept) ? ".png,.jpeg,.gif,.jpg" : accept;
            var name = helper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(
                ExpressionHelper.GetExpressionText(expression));
            var nameInputFile = $"{name}_Img";

            var inputBuilder = new TagBuilder("input");
            inputBuilder.Attributes.Add("type", "file");
            inputBuilder.Attributes.Add("id", name);
            inputBuilder.Attributes.Add("name", name);
            inputBuilder.Attributes.Add("class", "hidden");
            inputBuilder.Attributes.Add("value", "");
            inputBuilder.Attributes.Add("accept", accept);
            var inputFileImg = inputBuilder.ToString(TagRenderMode.Normal);

            var imgBuilder = new StringBuilder();
            imgBuilder.AppendLine(@"function _initImgTag_"+ nameInputFile+ "(){$('#" + nameInputFile +
                                                                         "').before(function(){var element;if($('#" + nameInputFile +
                                                                         "').prev('input[type=\"file\"]').length >0) return element; if(!$(this).prev().hasClass('input-ghost')){element=$('" +
                                                                         inputFileImg +
                                                                         "');;element.change(function(){if(element[0].files && element[0].files[0]){var reader=new FileReader();reader.onload=function(e){$('#" +
                                                                         nameInputFile +
                                                                         "').attr('src',e.target.result);};reader.readAsDataURL(element[0].files[0]);}});$(this).css('cursor','pointer');$(this).mousedown(function(){$(this).prev('#" +
                                                                         name +
                                                                         "').click();return false;});return element;} return element;});}  $( document ).ajaxComplete(function(event, request, settings ){_initImgTag_" + nameInputFile + "();}); $( document ).ready(function(event, request, settings ){_initImgTag_" + nameInputFile + "();});");

            RequireScriptCode(helper, MvcHtmlString.Create(imgBuilder.ToString()), ScriptPosition.BodyInside);

            var builder = new TagBuilder("img");
            builder.Attributes.Add("id", nameInputFile);
            builder.Attributes.Add("name", nameInputFile);
            builder.Attributes.Add("src", url);
            builder.Attributes.Add("onerror",
                "this.src='data:image/jpeg;base64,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'");
            builder.Attributes.Add("alt", altText);
            builder.MergeAttributes(new RouteValueDictionary(htmlAttributes));
            return MvcHtmlString.Create(builder.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString FileFor<TModel, TValue>(this HtmlHelper<TModel> helper,
            Expression<Func<TModel, TValue>> expression, string accept, bool multiple, object htmlAttributes = null)
        {
            accept = string.IsNullOrEmpty(accept) ? ".docx,.pdf" : accept;
            var name = helper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(
                ExpressionHelper.GetExpressionText(expression));
            var nameInputFile = $"inputFile_{name}";
            var builderInputFile = new TagBuilder("input");
            builderInputFile.Attributes.Add("type", "file");
            builderInputFile.Attributes.Add("id", name);
            builderInputFile.Attributes.Add("name", name);
            builderInputFile.Attributes.Add("class", "d-none");
            if (multiple) builderInputFile.Attributes.Add("multiple", "True");

            builderInputFile.Attributes.Add("accept", accept);
            var inputFileFile = builderInputFile.ToString(TagRenderMode.Normal);

            var builderInputText = new TagBuilder("input");
            builderInputText.Attributes.Add("type", "text");
            builderInputText.Attributes.Add("placeholder", AppProcessor.Messagor.GetMessage("Common_Message_Choose"));
            builderInputText.MergeAttributes(new RouteValueDictionary(htmlAttributes));

            var templateInputFile = @"<div class='input-group' id='" + nameInputFile +
                                    "'> <div class='input-group-prepend'><button class='btn-choose input-group-text' type='button'><i class='fa fa-folder-open'></i>&nbsp;" +
                                    AppProcessor.Messagor.GetMessage("Common_Message_Choose") + "</button></div>" +
                                    builderInputText.ToString(TagRenderMode.Normal) +
                                    "</div> " + (multiple
                                        ? "<div class='box-body hidden' id='SelectedFiles_" + name + "'><ul></ul></div>"
                                        : string.Empty);

            var scriptInputFileBuilder = new StringBuilder();
            scriptInputFileBuilder.AppendLine(@"function _initInputFile_" + name + "(){$('#" + nameInputFile +
                                              "').before(function(){if(!$(this).prev().hasClass('input-ghost')){var element=$('" +
                                              inputFileFile +
                                              "');element.attr('name',$(this).attr('name'));element.change(function(){$('#SelectedFiles_" +
                                              name +
                                              " ul').empty();if(element[0].files.length>1){element.next(element).find('input').val(element[0].files.length.toString()+' tệp tin');$.each(element[0].files,function(idx,f){$('#SelectedFiles_" +
                                              name +
                                              " ul').append('<li><p class=\"text-light-blue\">'+f.name+'</p></li>');});}else{element.next(element).find('input').val((element.val()).split(\'\\\\').pop());}});$(this).find('button.btn-choose').click(function(){element.click();});$(this).find('button.btn-reset').click(function(){element.val(null);$(this).parents('#" +
                                              nameInputFile +
                                              "').find('input').val('');});$(this).find('input').css('cursor','pointer');$(this).find('input').mousedown(function(){$(this).parents('#" +
                                              nameInputFile +
                                              "').prev().click();return false;});return element;}});} $(function(){ _initInputFile_" +
                                              name + "(); }); ");

            RequireScriptCode(helper, MvcHtmlString.Create(scriptInputFileBuilder.ToString()),
                ScriptPosition.BodyInside);

            return MvcHtmlString.Create(templateInputFile);
        }

        public static MvcHtmlString Button(this HtmlHelper helper, bool isModal, string buttonId, string urlAction,
            string icon, string label, object htmlAttributes = null)
        {
            var tmpUrlAction = urlAction;
            var index = tmpUrlAction?.IndexOf("?");
            if (index != null && index > 0)
                tmpUrlAction = tmpUrlAction.Substring(0, index.GetValueOrDefault(0));

            var pActions = !string.IsNullOrEmpty(tmpUrlAction) ? tmpUrlAction.Split('/') : new string[] { };
            pActions = pActions.Where(x => !string.IsNullOrEmpty(x)).ToArray();
            if (pActions.Length < 2) return null;
            if (pActions.Length == 2)
                if (!AuthorityExtensions.IsAllow(helper.ViewContext.RequestContext,
                        helper.ViewContext.RequestContext.HttpContext.User.Identity.Name, pActions[0], pActions[1]))
                    return null;

            if (pActions.Length == 3)
                if (!AuthorityExtensions.IsAllow(helper.ViewContext.RequestContext,
                        helper.ViewContext.RequestContext.HttpContext.User.Identity.Name, pActions[1], pActions[2],
                        pActions[0]))
                    return null;

            var builder = new TagBuilder("a");
            if (isModal)
            {
                builder.Attributes.Add("data-modal", "true");
                builder.Attributes.Add("data-modal-id", buttonId);
            }
            else
            {
                builder.Attributes.Add("id", buttonId);
            }

            builder.Attributes.Add("href", urlAction);
            builder.InnerHtml = $"{icon}&nbsp;{label}";

            builder.MergeAttributes(new RouteValueDictionary(htmlAttributes));
            return MvcHtmlString.Create(builder.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString ButtonSubmit(this HtmlHelper helper, string buttonId, string icon, string title,
            object htmlAttributes = null)
        {
            var builder = new TagBuilder("button");
            builder.Attributes.Add("type", "submit");
            builder.Attributes.Add("id", buttonId);
            builder.InnerHtml = $"{icon}&nbsp;{title}";
            builder.MergeAttributes(new RouteValueDictionary(htmlAttributes));
            return MvcHtmlString.Create(builder.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString TitleFor<TModel, TValue>(this HtmlHelper<TModel> html,
            Expression<Func<TModel, TValue>> expression, object htmlAttributes = null)
        {
            return TitleFor(html, expression, new RouteValueDictionary(htmlAttributes));
        }

        public static MvcHtmlString TitleFor<TModel, TValue>(this HtmlHelper<TModel> html,
            Expression<Func<TModel, TValue>> expression, IDictionary<string, object> htmlAttributes)
        {
            var metadata = ModelMetadata.FromLambdaExpression(expression, html.ViewData);
            var htmlFieldName = ExpressionHelper.GetExpressionText(expression);
            //var labelText = metadata.DisplayName ?? metadata.PropertyName ?? htmlFieldName.Split('.').Last();
            var labelText = metadata.DisplayName ?? (metadata.PropertyName != null
                ? AppProcessor.Messagor.GetMessage($"Label_{metadata.PropertyName}")
                : AppProcessor.Messagor.GetMessage($"Label_{htmlFieldName.Split('.').Last()}"));

            if (string.IsNullOrEmpty(labelText)) return MvcHtmlString.Empty;

            var isRequired = false;

            if (metadata.ContainerType != null)
                isRequired = metadata.ContainerType?.GetProperty(metadata.PropertyName ?? string.Empty)
                    ?.GetCustomAttributes(typeof(RequiredAttribute), false)
                    .Length == 1;

            var tag = new TagBuilder("label");
            tag.MergeAttributes(htmlAttributes);
            tag.Attributes.Add("for", html.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldId(htmlFieldName));


            if (isRequired)
            {
                var span = new TagBuilder("span");
                labelText += " (*)";
                span.Attributes.Add("class", "text-danger");
                span.SetInnerText(labelText);
                tag.InnerHtml = span.ToString(TagRenderMode.Normal);
            }
            else
            {
                tag.InnerHtml = labelText;
            }

            // assign <span> to <label> inner html

            return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
        }

        public static MvcHtmlString SelectFor<TModel, TValue>(this HtmlHelper<TModel> helper,
            Expression<Func<TModel, TValue>> expression, IEnumerable<SelectListItem> list, string optionLabel,
            object htmlAttributes = null) where TModel : class
        {
            if (expression == null) throw new ArgumentNullException(nameof(expression));
            var metadata = ModelMetadata.FromLambdaExpression(expression, helper.ViewData);
            var name = ExpressionHelper.GetExpressionText(expression);
            return SelectFor(helper, expression, metadata, name, optionLabel, list,
                HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes));
        }

        private static MvcHtmlString SelectFor<TModel, TValue>(this HtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, TValue>> expression, ModelMetadata metadata, string name, string optionLabel,
            IEnumerable<SelectListItem> list, IDictionary<string, object> htmlAttributes)
        {
            var fullName = htmlHelper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(name);
            if (string.IsNullOrEmpty(fullName)) throw new ArgumentException("name");

            var dropdown = new TagBuilder("select");
            dropdown.Attributes.Add("name", fullName);
            dropdown.Attributes.Add("id", fullName);
            dropdown.MergeAttributes(htmlAttributes);
            dropdown.MergeAttributes(htmlHelper.GetUnobtrusiveValidationAttributes(name, metadata));

            var options = new StringBuilder();

            // Make optionLabel the first item that gets rendered.
            if (optionLabel != null)
                options.Append("<option value='" + string.Empty + "'>" + optionLabel + "</option>");

            var value = htmlHelper.ViewData.Model == null
                ? default(TValue)
                : expression.Compile()(htmlHelper.ViewData.Model);
            var selected = value == null ? string.Empty : value.ToString();

            foreach (var gr in list.GroupBy(i => i.Group?.Name))
            {
                options.Append($"<optgroup label='{gr.Key}'>");
                gr.Select(item => item).ToList().ForEach(item =>
                {
                    if (item.Value == selected) item.Selected = true;
                    options.Append(
                        $"<option value='{item.Value}'{(item.Selected ? " selected " : "")}{(item.Disabled ? " disabled " : "")}>{item.Text}</option>");
                });
                options.Append("</optgroup>");
            }

            dropdown.InnerHtml = options.ToString();
            return MvcHtmlString.Create(dropdown.ToString(TagRenderMode.Normal));
        }

        #region Class

        private class RequiredScript
        {
            public string Source { get; set; }
            public IHtmlString RawCode { get; set; }
            public bool Async { get; set; }
            public bool Defer { get; set; }
            public ScriptPosition Position { get; set; }
        }

        private static IList<RequiredScript> Scripts
        {
            get
            {
                return HttpContext.Current.Items["RequiredScripts"] as IList<RequiredScript> ??
                       new List<RequiredScript>();
            }
            set { HttpContext.Current.Items["RequiredScripts"] = value; }
        }

        #endregion

        #region Script + CSS

        public static void RequireScriptCode(this HtmlHelper html, IHtmlString code,
            ScriptPosition position = ScriptPosition.BodyEnd)
        {
            var scripts = Scripts;
            if (!scripts.All(s => s == null || !s.RawCode.ToString().Equals(code.ToString()))) return;
            scripts.Add(new RequiredScript { RawCode = code, Position = position });
            Scripts = scripts;
        }

        public static IHtmlString RenderScripts(this HtmlHelper html, ScriptPosition position)
        {
            var builder = new StringBuilder();
            foreach (var script in Scripts.Where(s => s.Position == position))
                if (script.RawCode != null && !string.IsNullOrWhiteSpace(script.RawCode.ToString()))
                    builder.AppendLine("<script type='text/javascript'>" + script.RawCode + "</script>");
                else if (!string.IsNullOrWhiteSpace(script.Source))
                    builder.AppendLine("<script src='" + script.Source + "'" + (script.Defer ? " defer" : null) +
                                       (script.Async ? " async" : null) + "></script>");

            return new HtmlString(builder.ToString());
        }

        #endregion
    }
}