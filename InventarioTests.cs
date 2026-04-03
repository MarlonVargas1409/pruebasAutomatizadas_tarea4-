using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;
using System.Threading;

namespace SupermercadoTests
{
    [TestFixture]
    public class InventarioTests
    {
        private IWebDriver? driver;
        private ExtentReports? extent;
        private ExtentTest? test;
        private readonly string url = "http://localhost:3000";

        [OneTimeSetUp]
        public void IniciarReporte()
        {
            var sparkReporter = new ExtentSparkReporter("ReportePruebas.html");
            extent = new ExtentReports();
            extent.AttachReporter(sparkReporter);
        }

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(url);
            Thread.Sleep(2000); // Pausa inicial para que se vea la carga
        }

        [Test, Order(1)]
        public void Historia1_LoginExitoso()
        {
            test = extent?.CreateTest("Historia 1: Login Exitoso");
            
            driver!.FindElement(By.Id("username")).SendKeys("admin");
            Thread.Sleep(1000); // Pausa entre escribir usuario y clave
            driver.FindElement(By.Id("password")).SendKeys("1234");
            Thread.Sleep(1000);
            
            driver.FindElement(By.Id("btn-login")).Click();
            Thread.Sleep(4000); // PAUSA CLAVE: Ver la redirección al inventario
            
            TomarCaptura("1_Login_Exitoso");
            Assert.That(driver.Url, Does.Contain("inventario.html"));
            test?.Pass("Login visualizado correctamente.");
        }

        [Test, Order(2)]
        public void Historia2_CrearProducto()
        {
            test = extent?.CreateTest("Historia 2: Crear Producto");
            LoginManual();

            driver!.FindElement(By.Id("nombre")).SendKeys("Leche Selenium");
            Thread.Sleep(500);
            new SelectElement(driver.FindElement(By.Id("categoria"))).SelectByValue("Lácteos");
            Thread.Sleep(500);
            driver.FindElement(By.Id("precio")).SendKeys("75");
            Thread.Sleep(500);
            driver.FindElement(By.Id("stock")).SendKeys("10");
            Thread.Sleep(1000); // Ver el formulario lleno
            
            driver.FindElement(By.Id("btn-submit")).Click();
            Thread.Sleep(4000); // PAUSA CLAVE: Ver el producto nuevo en la tabla
            
            TomarCaptura("2_Producto_Creado");
            Assert.That(driver.PageSource, Does.Contain("Leche Selenium"));
        }

        [Test, Order(3)]
        public void Historia3_PruebaDeLimites_PrecioCero()
        {
            test = extent?.CreateTest("Historia 3: Prueba de Límites (Precio 0)");
            LoginManual();

            driver!.FindElement(By.Id("nombre")).SendKeys("Producto Fallido");
            driver.FindElement(By.Id("precio")).SendKeys("0"); 
            Thread.Sleep(1500);
            
            driver.FindElement(By.Id("btn-submit")).Click();
            Thread.Sleep(3000); // Ver que el navegador bloquea el envío (burbuja de HTML5)
            
            TomarCaptura("3_Prueba_Limites_Bloqueada");
            string valorPrecio = driver.FindElement(By.Id("precio")).GetAttribute("value") ?? "";
            Assert.That(valorPrecio, Is.EqualTo("0"));
        }

        [Test, Order(4)]
        public void Historia4_EditarProducto()
        {
            test = extent?.CreateTest("Historia 4: Editar Producto");
            LoginManual();

            driver!.FindElement(By.Id("btn-edit-0")).Click();
            Thread.Sleep(2000); // Ver cómo se llenó el formulario para editar
            
            var campoNombre = driver.FindElement(By.Id("nombre"));
            campoNombre.Clear();
            campoNombre.SendKeys("Producto Editado con Éxito");
            Thread.Sleep(1500);
            
            driver.FindElement(By.Id("btn-submit")).Click();
            Thread.Sleep(4000); // Ver el cambio reflejado en la tabla
            
            TomarCaptura("4_Producto_Editado");
            Assert.That(driver.PageSource, Does.Contain("Producto Editado"));
        }

        [Test, Order(5)]
        public void Historia5_BorrarProducto()
        {
            test = extent?.CreateTest("Historia 5: Borrar Producto");
            LoginManual();

            driver!.FindElement(By.Id("btn-delete-0")).Click();
            Thread.Sleep(2000); // Pausa para que se vea el cuadro de confirmación arriba
            
            driver.SwitchTo().Alert().Accept();
            Thread.Sleep(4000); // Pausa final para ver que la fila desapareció
            
            TomarCaptura("5_Producto_Borrado");
        }

        [TearDown]
        public void Cleanup()
        {
            Thread.Sleep(2000); // Pausa antes de cerrar la ventana del navegador
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }

        [OneTimeTearDown]
        public void FinalizarReporte()
        {
            extent?.Flush();
        }

        private void LoginManual()
        {
            driver!.FindElement(By.Id("username")).SendKeys("admin");
            driver.FindElement(By.Id("password")).SendKeys("1234");
            driver.FindElement(By.Id("btn-login")).Click();
            Thread.Sleep(1500); // Esperar que cargue el inventario antes de la prueba
        }

        private void TomarCaptura(string nombre)
        {
            if (driver is ITakesScreenshot ts)
            {
                Screenshot screenshot = ts.GetScreenshot();
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombre + ".png");
                screenshot.SaveAsFile(path);
            }
        }
    }
}