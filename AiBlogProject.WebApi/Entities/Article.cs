namespace AiBlogProject.WebApi.Entities
{
    public class Article
    {
        public int ArticleId { get; set; }  
        public string Title { get; set; }    
        public string CoverImageUrl { get; set; }   // Kapak fotoğrafı 
        public string MainImageUrl { get; set; }   
        public string Content { get; set; }   // Makale içeriği
        public DateTime CreateDate { get; set; }   // Makale oluşturulma tarihi
       

    }
}
    