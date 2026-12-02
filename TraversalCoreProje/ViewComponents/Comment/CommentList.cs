using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace TraversalCoreProje.ViewComponents.Comment
{
    public class CommentList : ViewComponent
    {
        CommentManager cm = new CommentManager(new EfCommentDal());
        Context c = new Context();
        public IViewComponentResult Invoke(int id)
        {
            ViewBag.commentCount = c.Comments.Where(x => x.DestinationId == id).Count();
            var values = cm.TGetListCommentWithDestinationAndUser(id);
            return View(values);
        }
    }
}
