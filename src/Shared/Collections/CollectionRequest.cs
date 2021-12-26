namespace Hooop.Shared.Collections
{
    public static class CollectionRequest
    {
        public class GetIndex
        {
            public string Name { get; set; }
            public string Description { get; set; }
        }
        public class GetDetail
        {
            public int CollectionId { get; set; }
        }
        public class Create
        {
            public CollectionDTO.Create Collection { get; set; }
        }
        public class GetList
        {
            public int CollectionId { get; set; }
            public string Name { get; set; }
        }
        public class Edit
        {
            public int CollectionId { get; set; }
            public CollectionDTO.Create Collection { get; set; }
            public bool LogoImageChanged { get; set; }
            public bool FeatureImageChanged { get; set; }
            public bool BannerImageChanged { get; set; }
        }
        public class Delete
        {
            public int CollectionId { get; set; }
        }

    }

}
