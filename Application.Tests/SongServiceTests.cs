using Application.Services;

namespace Application.Test
{
    [TestClass]
    public class SongServiceTests
    {
        [TestMethod]
        public void GetAll_ReturnsAllSongs()
        {
            // Arrange
            var repository = new MockSongRepository();
            var service = new SongService(repository);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.HasCount(2, result);
        }
    }   
}