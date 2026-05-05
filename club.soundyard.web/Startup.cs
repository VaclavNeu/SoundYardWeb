using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
using club.soundyard.web.Models;

[assembly: OwinStartupAttribute(typeof(club.soundyard.web.Startup))]
namespace club.soundyard.web
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            CreateRoles();
        }
        private void CreateRoles()
        {
            using (var context = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<ApplicationRole>(new RoleStore<ApplicationRole>(context));

                if (!roleManager.RoleExists("Admin"))
                {
                    var role = new ApplicationRole("Admin", "Souhlasím");
                    roleManager.Create(role);
                }

                if (!roleManager.RoleExists("User"))
                {
                    var role = new ApplicationRole("User", "Souhlasím");
                    roleManager.Create(role);
                }

                if (!roleManager.RoleExists("Visitor"))
                {
                    var role = new ApplicationRole("Visitor", "Nesouhlasím");
                    roleManager.Create(role);
                }
            }
        }
    }
}