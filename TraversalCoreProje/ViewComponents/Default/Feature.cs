using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProje.ViewComponents.Default
{
    public class Feature : ViewComponent
    {
        FeatureManager fm  = new FeatureManager(new EfFeatureDal());
        public IViewComponentResult Invoke()
        {
            return View();    
        }
    }
}
