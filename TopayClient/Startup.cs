using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TopayClient.Startup))]
namespace TopayClient
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
