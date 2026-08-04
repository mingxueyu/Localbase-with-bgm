using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Bakabase.Abstractions.Models.View;
using Bakabase.Infrastructures.Components.Gui;
using Bakabase.InsideWorld.Business.Components.Gui;
using Bakabase.Modules.ThirdParty.Components;
using Bootstrap.Components.Miscellaneous.ResponseBuilders;
using Bootstrap.Models.Constants;
using Bootstrap.Models.ResponseModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Swashbuckle.AspNetCore.Annotations;

namespace Bakabase.Service.Controllers
{
    [Route("~/gui")]
    public class GuiController : Controller
    {
        private readonly IGuiAdapter _guiAdapter;
        private readonly IHubContext<WebGuiHub, IWebGuiClient> _hubContext;

        public GuiController(IGuiAdapter guiAdapter, IHubContext<WebGuiHub, IWebGuiClient> hubContext)
        {
            _guiAdapter = guiAdapter;
            _hubContext = hubContext;
        }

        [HttpGet("url")]
        [SwaggerOperation(OperationId = "OpenUrlInDefaultBrowser")]
        public async Task<BaseResponse> OpenUrlInDefaultBrowser(string url)
        {
            // Only ever hand http/https URLs to the OS shell launcher. Anything else
            // (file://, a local executable path, an arbitrary protocol handler) would let
            // any caller of this unauthenticated endpoint launch processes on the machine.
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return BaseResponseBuilder.Build(ResponseCode.InvalidPayloadOrOperation,
                    "Only http/https URLs can be opened.");
            }

            Process.Start(new ProcessStartInfo(url) {UseShellExecute = true});
            return BaseResponseBuilder.Ok;
        }

        [HttpGet("chrome-url")]
        [SwaggerOperation(OperationId = "OpenUrlInChrome")]
        public async Task<BaseResponse> OpenUrlInChrome(string url)
        {
            // Same http/https guard as OpenUrlInDefaultBrowser — Chrome gets
            // launched as a child process, so anything but a plain web URL
            // could start arbitrary executables on the machine.
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return BaseResponseBuilder.Build(ResponseCode.InvalidPayloadOrOperation,
                    "Only http/https URLs can be opened.");
            }

            ChromeUrlOpener.OpenUrlInChromeIfAvailable(url);
            return BaseResponseBuilder.Ok;
        }

        [HttpPost("test-notification")]
        [SwaggerOperation(OperationId = "SendTestNotification")]
        public async Task<BaseResponse> SendTestNotification([FromBody] AppNotificationMessageViewModel notification)
        {
            await _hubContext.Clients.All.OnNotification(notification);
            return BaseResponseBuilder.Ok;
        }
    }
}