using System.Collections.Generic;

namespace TraversalCoreProje.Areas.Admin.Models
{
    public class ApiMovieResponse
    {
        public string rating { get; set; }
        public List<ApiMovieViewModel> result { get; set; }
    }
}
