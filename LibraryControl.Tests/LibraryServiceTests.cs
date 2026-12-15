using LibraryControl.Core;
using Moq;
using NUnit.Framework;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }

    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    [TestCase(4,true)]
    [TestCase(5,false)]
    [TestCase(6,false)]
    public void CanBorrow_TooManyBooks_ReturnFalse(int currLoans, bool expected)
    {
        var mock = new Mock<IDailyRateService>();
        var service = new LibraryService(mock.Object);

        bool result = service.CanBorrow(currLoans);

        Assert.That(result, Is.EqualTo(expected));

    }
    // 2. Assert.Throws при -1 заети книги.
    [Test]
    public void CanBorrow_NegativeBooks_Throws()
    {
        var mock = new Mock<IDailyRateService>();
        var service = new LibraryService(mock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(()=>service.CanBorrow(-1));
    }
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    [Test]
    public void GetDailyRate_Returns_Correctly()
    {
        var mock = new Mock<IDailyRateService>();
        mock.Setup(x => x.GetDailyRate("STUDENT")).Returns(0.50m);

        var service = new LibraryService(mock.Object);
        decimal result = service.CalculateFine(4, "STUDENT");
        Assert.That(result, Is.EqualTo(2m));

        // 4. Verify / Times.Once за валидно закъснение.
        mock.Verify(x => x.GetDailyRate("STUDENT"), Times.Once());
    }
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
    [Test]
    public void CalculateFine_and_GetDailyRate_ShouldHaveExpectedBehaviour()
    {
        var mock = new Mock<IDailyRateService>();
        var service = new LibraryService(mock.Object);
        decimal result = service.CalculateFine(0, "STUDENT");
        Assert.That(result, Is.EqualTo(0m));

        mock.Verify(x => x.GetDailyRate("STUDENT"), Times.Never(), It.IsAny<string>());
    }
}
