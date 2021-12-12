using System;


namespace Hooop.Shared.Categories
{
    public static class CategoryDTO
    {
        public class Index
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string FeatureImage { get; set; }
        }

        public class Detail : Index
        {
            public string Description { get; set; }
        }
        public class Create
        {
            public string Name { get; set; }
            public string FeatureImage { get; set; }
            public string Description { get; set; }
        }

    }
}
