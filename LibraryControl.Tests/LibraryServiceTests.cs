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
    // 4. Verify / Times.Once за валидно закъснение.
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
}
