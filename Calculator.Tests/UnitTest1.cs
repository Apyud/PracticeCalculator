namespace PracticeCalculator.Tests
{
    public class Tests
    {
        private Calculator calculator;
        [SetUp]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [Test]
        public void AdditionalNumbersReturnCorrectSum()
        {
            int result = calculator.Additional(5, 3);
            Assert.That(result, Is.EqualTo(8)); 
        }
        [Test]
        public void SubstractionNumbersReturnCorrectSub()
        {
            int result = calculator.Subtraction(5, 3);
            Assert.That (result, Is.EqualTo(2));
        }
        [Test]
        public void MultiplicationNumbersReturnCorrectSub()
        {
            int result = calculator.Multiplication(5,3);
            Assert.That(result, Is.EqualTo(15));
        }
        [Test]
        public void DivisionNumbersReturnThrowsDivideByZeroException()
        {
            var calculator = new Calculator();
            Assert.Throws<DivideByZeroException>(() => calculator.Division(10, 0));
        }
    }
}