using System;
using System.Collections.Generic;

namespace DestinationVerse.ViewModels.Destination
{
    public class DestinationQueryModel
    {
        public string? SearchTerm { get; set; }

        public int? RegionId { get; set; }

        public int? CategoryId { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 6;

        public int TotalCount { get; set; }

        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public IEnumerable<Data.Entities.Destination> Destinations { get; set; } = new List<Data.Entities.Destination>();

        public IEnumerable<Data.Entities.Destination> TopRecommended { get; set; } = new List<Data.Entities.Destination>();

        public IEnumerable<RegionSelectViewModel> Regions { get; set; } = new List<RegionSelectViewModel>();

        public IEnumerable<CategorySelectViewModel> Categories { get; set; } = new List<CategorySelectViewModel>();
    }
}
