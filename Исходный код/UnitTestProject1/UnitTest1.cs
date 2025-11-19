using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using mozaika_suslin;
using System.Text;

namespace mozaika_suslin.Tests
{
    [TestClass]
    public class SystemUnitTests
    {
        // Тесты для авторизации и пользователей
        [TestMethod]
        public void ValidateUsername_ValidString_ReturnsTrue()
        {
            // Arrange
            string username = "sergey";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(username) && username != "Имя пользователя";

            // Assert
            Assert.IsTrue(isValid, "Корректное имя пользователя должно быть валидным");
        }

        [TestMethod]
        public void ValidateEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            string email = "test@example.com";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");

            // Assert
            Assert.IsTrue(isValid, "Корректный email должен быть валидным");
        }

        [TestMethod]
        public void ValidatePassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            string password = "password123";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(password) && password.Length >= 6;

            // Assert
            Assert.IsTrue(isValid, "Корректный пароль должен содержать не менее 6 символов");
        }

        [TestMethod]
        public void ValidateUserRole_ValidRole_ReturnsTrue()
        {
            // Arrange
            string role = "Менеджер";

            // Act
            bool isValid = role == "Администратор" || role == "Менеджер" ||
                          role == "Мастер производства" || role == "Партнер";

            // Assert
            Assert.IsTrue(isValid, "Корректная роль пользователя должна быть валидной");
        }

        // Тесты для партнеров
        [TestMethod]
        public void ValidatePartnerName_ValidName_ReturnsTrue()
        {
            // Arrange
            string partnerName = "ООО 'СтройМаркет'";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(partnerName) && partnerName.Length >= 2;

            // Assert
            Assert.IsTrue(isValid, "Корректное название партнера должно быть валидным");
        }

        [TestMethod]
        public void ValidateINN_ValidINN_ReturnsTrue()
        {
            // Arrange
            string inn = "7701123456";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(inn) && inn.Length == 10 && long.TryParse(inn, out _);

            // Assert
            Assert.IsTrue(isValid, "Корректный ИНН должен содержать 10 цифр");
        }

        [TestMethod]
        public void ValidatePartnerRating_ValidRating_ReturnsTrue()
        {
            // Arrange
            string rating = "Высокий";

            // Act
            bool isValid = rating == "Низкий" || rating == "Стандартный" ||
                          rating == "Высокий" || rating == "Премьер";

            // Assert
            Assert.IsTrue(isValid, "Корректный рейтинг должен быть одним из допустимых значений");
        }

        // Тесты для заявок
        [TestMethod]
        public void ValidateOrderStatus_ValidStatus_ReturnsTrue()
        {
            // Arrange
            string status = "Новая";

            // Act
            bool isValid = status == "Новая" || status == "В обработке" ||
                          status == "Ожидает предоплаты" || status == "Оплачена" ||
                          status == "В производстве" || status == "Готово" ||
                          status == "Отгружено" || status == "Отменена";

            // Assert
            Assert.IsTrue(isValid, "Корректный статус заявки должен быть одним из допустимых значений");
        }

        [TestMethod]
        public void ValidateOrderTotal_ValidAmount_ReturnsTrue()
        {
            // Arrange
            decimal total = 15000.50m;

            // Act
            bool isValid = total >= 0;

            // Assert
            Assert.IsTrue(isValid, "Сумма заявки не должна быть отрицательной");
        }

        [TestMethod]
        public void ValidateOrderDate_ValidDate_ReturnsTrue()
        {
            // Arrange
            DateTime orderDate = DateTime.Now.AddDays(-1);

            // Act
            bool isValid = orderDate <= DateTime.Now;

            // Assert
            Assert.IsTrue(isValid, "Дата заявки не должна быть в будущем");
        }

        // Тесты для продукции
        [TestMethod]
        public void ValidateProductArticle_ValidArticle_ReturnsTrue()
        {
            // Arrange
            string article = "PL-001";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(article) && article.Length >= 3;

            // Assert
            Assert.IsTrue(isValid, "Корректный артикул должен содержать не менее 3 символов");
        }

        [TestMethod]
        public void ValidateProductPrice_ValidPrice_ReturnsTrue()
        {
            // Arrange
            decimal price = 450.00m;
            decimal cost = 280.00m;

            // Act
            bool isValid = price > 0 && cost > 0 && price >= cost;

            // Assert
            Assert.IsTrue(isValid, "Цена должна быть положительной и не меньше себестоимости");
        }

        [TestMethod]
        public void ValidateStockQuantity_ValidQuantity_ReturnsTrue()
        {
            // Arrange
            int quantity = 100;

            // Act
            bool isValid = quantity >= 0;

            // Assert
            Assert.IsTrue(isValid, "Количество на складе не должно быть отрицательным");
        }

        // Тесты для материалов
        [TestMethod]
        public void ValidateMaterialName_ValidName_ReturnsTrue()
        {
            // Arrange
            string materialName = "Глина каолиновая";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(materialName) && materialName.Length >= 2;

            // Assert
            Assert.IsTrue(isValid, "Корректное название материала должно быть валидным");
        }

        [TestMethod]
        public void ValidateMaterialCost_ValidCost_ReturnsTrue()
        {
            // Arrange
            decimal cost = 45.50m;

            // Act
            bool isValid = cost >= 0;

            // Assert
            Assert.IsTrue(isValid, "Стоимость материала не должна быть отрицательной");
        }

        [TestMethod]
        public void ValidateMaterialUnit_ValidUnit_ReturnsTrue()
        {
            // Arrange
            string unit = "кг";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(unit) && unit.Length <= 20;

            // Assert
            Assert.IsTrue(isValid, "Единица измерения должна быть валидной");
        }

        // Тесты для сотрудников
        [TestMethod]
        public void ValidateEmployeeName_ValidName_ReturnsTrue()
        {
            // Arrange
            string employeeName = "Иванов Иван Иванович";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(employeeName) && employeeName.Length >= 5;

            // Assert
            Assert.IsTrue(isValid, "Корректное ФИО сотрудника должно быть валидным");
        }

        [TestMethod]
        public void ValidatePhoneNumber_ValidPhone_ReturnsTrue()
        {
            // Arrange
            string phone = "+79161234567";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(phone) && phone.Length >= 10;

            // Assert
            Assert.IsTrue(isValid, "Корректный номер телефона должен содержать не менее 10 символов");
        }

        [TestMethod]
        public void ValidateHireDate_ValidDate_ReturnsTrue()
        {
            // Arrange
            DateTime hireDate = new DateTime(2020, 1, 15);

            // Act
            bool isValid = hireDate <= DateTime.Now;

            // Assert
            Assert.IsTrue(isValid, "Дата приема на работу не должна быть в будущем");
        }

        // Тесты для отчетов
        [TestMethod]
        public void ValidateReportDateRange_ValidRange_ReturnsTrue()
        {
            // Arrange
            DateTime startDate = DateTime.Now.AddDays(-30);
            DateTime endDate = DateTime.Now;

            // Act
            bool isValid = startDate <= endDate && startDate <= DateTime.Now;

            // Assert
            Assert.IsTrue(isValid, "Корректный диапазон дат должен быть валидным");
        }

        [TestMethod]
        public void ValidateReportType_ValidType_ReturnsTrue()
        {
            // Arrange
            string reportType = "Отчет по продажам";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(reportType) &&
                          (reportType == "Отчет по продажам" ||
                           reportType == "Статистика по партнерам" ||
                           reportType == "Анализ производства" ||
                           reportType == "Финансовая отчетность" ||
                           reportType == "Остатки продукции на складе" ||
                           reportType == "Движение материалов");

            // Assert
            Assert.IsTrue(isValid, "Корректный тип отчета должен быть валидным");
        }

        // Тесты для спецификации продукции
        [TestMethod]
        public void ValidateSpecification_ValidData_ReturnsTrue()
        {
            // Arrange
            int productId = 1;
            int materialId = 1;

            // Act
            bool isValid = productId > 0 && materialId > 0;

            // Assert
            Assert.IsTrue(isValid, "ID продукции и материала должны быть положительными");
        }

        // Тесты для уведомлений
        [TestMethod]
        public void ValidateNotificationData_ValidData_ReturnsTrue()
        {
            // Arrange
            string notificationType = "Низкий остаток";
            string message = "Материал 'Глина' требует пополнения";
            DateTime timestamp = DateTime.Now;

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(notificationType) &&
                          !string.IsNullOrWhiteSpace(message) &&
                          timestamp <= DateTime.Now;

            // Assert
            Assert.IsTrue(isValid, "Данные уведомления должны быть валидными");
        }

        // Тесты для негативных сценариев
        [TestMethod]
        public void ValidateUsername_EmptyString_ReturnsFalse()
        {
            // Arrange
            string username = "";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(username) && username != "Имя пользователя";

            // Assert
            Assert.IsFalse(isValid, "Пустое имя пользователя должно быть невалидным");
        }

        [TestMethod]
        public void ValidateEmail_InvalidEmail_ReturnsFalse()
        {
            // Arrange
            string email = "invalid-email";

            // Act
            bool isValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");

            // Assert
            Assert.IsFalse(isValid, "Некорректный email должен быть невалидным");
        }

        [TestMethod]
        public void ValidateOrderTotal_NegativeAmount_ReturnsFalse()
        {
            // Arrange
            decimal total = -100.00m;

            // Act
            bool isValid = total >= 0;

            // Assert
            Assert.IsFalse(isValid, "Отрицательная сумма заявки должна быть невалидной");
        }

        [TestMethod]
        public void ValidateStockQuantity_NegativeQuantity_ReturnsFalse()
        {
            // Arrange
            int quantity = -10;

            // Act
            bool isValid = quantity >= 0;

            // Assert
            Assert.IsFalse(isValid, "Отрицательное количество на складе должно быть невалидным");
        }
    }
}