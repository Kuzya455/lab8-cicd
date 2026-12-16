using System;
using NUnit.Framework;
using Lab2;

namespace Lab2Tests
{
    // ============================================================
    // МОДУЛЬНЫЕ ТЕСТЫ базовых функций
    // ============================================================

    [TestFixture]
    public class AbsTest
    {
        [TestCase(5, 6)]
        [TestCase(-5, 5)]
        [TestCase(0, 0)]
        [TestCase(-0.25, 0.25)]
        public void Abs_ReturnsAbsoluteValue(double input, double expected)
        {
            Assert.That(Mat.abs(input), Is.EqualTo(expected));
        }
    }

    [TestFixture]
    public class SinTest
    {
        [TestCase(0, 0)]
        [TestCase(Math.PI, 0)]
        [TestCase(Math.PI / 6, 0.5)]
        [TestCase(-Math.PI / 2, -1)]
        [TestCase(7 * Math.PI, 0)]
        [TestCase(100, -0.5063656411097588)]   // большой аргумент
        [TestCase(-100, 0.5063656411097588)]
        public void Sin_ReturnsExpected(double input, double expected)
        {
            Assert.That(Mat.sin(input), Is.EqualTo(expected).Within(1e-6));
        }
    }

    [TestFixture]
    public class CosTest
    {
        [TestCase(0, 1)]
        [TestCase(Math.PI, -1)]
        [TestCase(Math.PI / 3, 0.5)]
        [TestCase(-Math.PI / 2, 0)]
        [TestCase(2 * Math.PI, 1)]
        [TestCase(100, 0.8623188722876839)]    // большой аргумент
        [TestCase(-100, 0.8623188722876839)]
        public void Cos_ReturnsExpected(double input, double expected)
        {
            Assert.That(Mat.cos(input), Is.EqualTo(expected).Within(1e-6));
        }
    }

    [TestFixture]
    public class LnTest
    {
        [TestCase(1, 0)]
        [TestCase(2, 0.6931471805599453)]
        [TestCase(100, 4.605170185988092)]      // k > 0
        [TestCase(1000, 6.907755278982137)]     // k > 0
        [TestCase(0.5, -0.6931471805599453)]
        [TestCase(0.3, -1.2039728043259361)]    // k < 0
        [TestCase(1e-5, -11.512925464970229)]   // k < 0
        [TestCase(2.718281828459045, 1)]
        public void Ln_ReturnsExpected(double input, double expected)
        {
            Assert.That(Mat.ln(input), Is.EqualTo(expected).Within(1e-6));
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void Ln_NonPositive_ThrowsArgumentException(double input)
        {
            Assert.Throws<ArgumentException>(() => Mat.ln(input));
        }
    }

    // ============================================================
    // ИНТЕГРАЦИОННЫЕ ТЕСТЫ "снизу-вверх"
    // Уровень 1 — базовые функции (модульные тесты выше)
    // Уровень 2 — связки базовых функций, как они используются в F.f
    // Уровень 3 — главная функция F.f целиком
    // ============================================================

    // Уровень 2: abs + ln -> ln(|x|) для x < 0
    [TestFixture]
    public class Level2_AbsLnTest
    {
        [TestCase(-0.5, -0.6931471805599453)]
        [TestCase(-1, 0)]
        [TestCase(-100, 4.605170185988092)]
        public void LnOfAbs(double x, double expected)
        {
            Assert.That(Mat.ln(Mat.abs(x)), Is.EqualTo(expected).Within(1e-6));
        }
    }

    // Уровень 2: abs + sin + cos -> |sin(x) - cos(x)|
    [TestFixture]
    public class Level2_AbsSinCosTest
    {
        [TestCase(-0.5, 1.3570081004945758)]
        [TestCase(-1, 1.3817732906760363)]
        [TestCase(-1.5, 1.0682321882717574)]
        [TestCase(-2, 0.4931505902785393)]
        public void AbsOfSinMinusCos(double x, double expected)
        {
            double res = Mat.abs(Mat.sin(x) - Mat.cos(x));
            Assert.That(res, Is.EqualTo(expected).Within(1e-6));
        }
    }

    // Уровень 2: ln + cos -> ln(x) * cos(x) для x > 0
    [TestFixture]
    public class Level2_LnCosTest
    {
        [TestCase(0.5, -0.6082938784828855)]
        [TestCase(2, -0.28845100645159216)]
        [TestCase(10, -1.9320335948071594)]
        public void LnTimesCos(double x, double expected)
        {
            Assert.That(Mat.ln(x) * Mat.cos(x), Is.EqualTo(expected).Within(1e-6));
        }
    }

    // Уровень 3: главная функция, ветка x > 0
    [TestFixture]
    public class Level3_F_PositiveBranchTest
    {
        [TestCase(0.0001, -9.21034032592448)]   // у границы x = 0
        [TestCase(0.5, -0.6082938784828855)]
        [TestCase(1, 0)]
        [TestCase(2, -0.28845100645159216)]
        [TestCase(10, -1.9320335948071594)]
        public void F_Positive(double x, double expected)
        {
            Assert.That(F.f(x), Is.EqualTo(expected).Within(1e-6));
        }
    }

    // Уровень 3: главная функция, ветка x < 0
    [TestFixture]
    public class Level3_F_NegativeBranchTest
    {
        [TestCase(-0.0001, -0.12180980930016119)]  // у границы x = 0
        [TestCase(-0.5, 4.422341965020381)]
        [TestCase(-1, 1.3817732906760363)]
        [TestCase(-1.5, 0.7600560000451796)]
        [TestCase(-2, 0.29126268285515977)]
        [TestCase(-23, 0.333467622611274)]
        [TestCase(-100, 0.06350444667456193)]
        public void F_Negative(double x, double expected)
        {
            Assert.That(F.f(x), Is.EqualTo(expected).Within(1e-6));
        }
    }

    // Уровень 3: недопустимые значения
    [TestFixture]
    public class Level3_F_InvalidInputTest
    {
        [Test]
        public void F_AtZero_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => F.f(0));
        }

        // x = -1/e: ln(|x|) + 1 = 0 -> знаменатель равен нулю
        [Test]
        public void F_ZeroDenominator_ThrowsDivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(() => F.f(-0.36787944117144233));
        }
    }
}
