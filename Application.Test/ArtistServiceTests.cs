using Application.Services;

namespace Application.Test
{
    [TestClass]
    public class ArtistServiceTests
    {
        [TestMethod]
        public void GetAll_ReturnsArtists()
        {
            // Arrange
            MockArtistRepository repository = new MockArtistRepository();
            ArtistService service = new ArtistService(repository);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.HasCount(2, result);
            Assert.AreEqual("Artist One", result[0].Name);
            Assert.AreEqual("Description", result[0].Description);
            Assert.AreEqual("Artist Two", result[1].Name);
            Assert.AreEqual("Description", result[1].Description);
        }
    }
}