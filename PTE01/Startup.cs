using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(PTE01.Startup))]

namespace PTE01 
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Dòng này sẽ tìm và map tất cả các Hub SignalR của bạn
            app.MapSignalR();
        }
    }
}