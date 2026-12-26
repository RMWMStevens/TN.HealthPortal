using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using TN.HealthPortal.API.Controllers;
using TN.HealthPortal.API.Helpers;
using TN.HealthPortal.Logic.DTOs;
using TN.HealthPortal.Logic.DTOs.DropdownOptions;
using TN.HealthPortal.Logic.Entities;
using TN.HealthPortal.Logic.Services;
using Xunit;

namespace TN.HealthPortal.API.Tests.Controllers
{
    public class DewormingSchemesControllerTests
    {
        private readonly DewormingSchemesController sut;
        private readonly Mock<IDewormingSchemeService> dewormingSchemeServiceMock;
        private readonly Mock<IFarmService> farmServiceMock;
        private readonly Mock<IIdentityHelper> identityHelperMock;
        private readonly Mock<IMapper> mapperMock;

        private readonly string blnNumber = "005630";

        public DewormingSchemesControllerTests()
        {
            dewormingSchemeServiceMock = new Mock<IDewormingSchemeService>();
            farmServiceMock = new Mock<IFarmService>();
            identityHelperMock = new Mock<IIdentityHelper>();
            mapperMock = new Mock<IMapper>();

            sut = new DewormingSchemesController(
                dewormingSchemeServiceMock.Object,
                farmServiceMock.Object,
                identityHelperMock.Object,
                mapperMock.Object);
        }

        [Fact]
        public async Task GetByBlnNumberAsync_ShouldReturnOk_WhenDewormingSchemesExists()
        {
            // Arrange
            var veterinarian = new Veterinarian();
            var dewormingSchemes = new List<DewormingScheme> { new DewormingScheme() };
            var dewormingSchemesDto = new List<DewormingSchemeDto> { new DewormingSchemeDto() };

            SetLoggedInVeterinarian(veterinarian);
            farmServiceMock.Setup(_ => _.GetByBlnNumberAsync(blnNumber, veterinarian))
                .ReturnsAsync(new Farm());
            dewormingSchemeServiceMock.Setup(_ => _.GetByBlnNumberAsync(blnNumber))
                .ReturnsAsync(dewormingSchemes);

            mapperMock.Setup(_ => _.Map<IEnumerable<DewormingSchemeDto>>(dewormingSchemes))
                .Returns(dewormingSchemesDto);

            // Act
            var result = await sut.GetByBlnNumberAsync(blnNumber);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<DewormingSchemeDto>>(okResult.Value);
            Assert.Equal(dewormingSchemesDto, returnValue);
        }

        [Fact]
        public async Task GetByBlnNumberAsync_ShouldReturnNotFound_WhenVeterinarianHasNoAccess()
        {
            // Arrange
            var veterinarian = new Veterinarian();

            SetLoggedInVeterinarian(veterinarian);
            farmServiceMock.Setup(_ => _.GetByBlnNumberAsync(blnNumber, veterinarian))
                .ReturnsAsync((Farm?)null);

            // Act
            var result = await sut.GetByBlnNumberAsync(blnNumber);

            // Assert
            Assert.IsType<NotFoundResult>(result);
            dewormingSchemeServiceMock.Verify(_ => _.GetByBlnNumberAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnOk()
        {
            // Arrange
            var veterinarian = new Veterinarian();
            var dewormingSchemeDto = new DewormingSchemeDto { FarmBlnNumber = blnNumber };
            var dewormingScheme = new DewormingScheme { FarmBlnNumber = blnNumber };

            SetLoggedInVeterinarian(veterinarian);
            farmServiceMock.Setup(_ => _.GetByBlnNumberAsync(blnNumber, veterinarian))
                .ReturnsAsync(new Farm());
            mapperMock.Setup(_ => _.Map<DewormingScheme>(dewormingSchemeDto))
                .Returns(dewormingScheme);

            // Act
            var result = await sut.AddAsync(dewormingSchemeDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<string>(okResult.Value);
            Assert.Equal($"Deworming scheme created for farm with BlnNumber {dewormingSchemeDto.FarmBlnNumber}", returnValue);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnNotFound_WhenVeterinarianHasNoAccess()
        {
            // Arrange
            var veterinarian = new Veterinarian();
            var dewormingSchemeDto = new DewormingSchemeDto { FarmBlnNumber = blnNumber };

            SetLoggedInVeterinarian(veterinarian);
            farmServiceMock.Setup(_ => _.GetByBlnNumberAsync(blnNumber, veterinarian))
                .ReturnsAsync((Farm?)null);

            // Act
            var result = await sut.AddAsync(dewormingSchemeDto);

            // Assert
            Assert.IsType<NotFoundResult>(result);
            dewormingSchemeServiceMock.Verify(_ => _.AddAsync(It.IsAny<DewormingScheme>()), Times.Never);
        }

        [Fact]
        public async Task GetDropdownOptionsAsync_ShouldReturnOk()
        {
            // Arrange
            var products = new List<Product> { new Product() };
            var manufacturers = new List<Manufacturer> { new Manufacturer() };

            var productsDto = new List<ProductDto> { new ProductDto() };
            var manufacturersDto = new List<ManufacturerDto> { new ManufacturerDto() };

            var expectedDropdownOptionsDto = new DewormingSchemeDropdownOptionsDto
            {
                Products = productsDto,
                Manufacturers = manufacturersDto
            };

            dewormingSchemeServiceMock.Setup(_ => _.GetProductDropdownOptionsAsync())
                .ReturnsAsync(products);
            dewormingSchemeServiceMock.Setup(_ => _.GetManufacturerDropdownOptionsAsync())
                .ReturnsAsync(manufacturers);

            mapperMock.Setup(_ => _.Map<IEnumerable<ProductDto>>(products))
                .Returns(productsDto);
            mapperMock.Setup(_ => _.Map<IEnumerable<ManufacturerDto>>(manufacturers))
                .Returns(manufacturersDto);

            // Act
            var result = await sut.GetDropdownOptionsAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<DewormingSchemeDropdownOptionsDto>(okResult.Value);
            Assert.Equal(expectedDropdownOptionsDto.Products, returnValue.Products);
            Assert.Equal(expectedDropdownOptionsDto.Manufacturers, returnValue.Manufacturers);
        }

        private void SetLoggedInVeterinarian(Veterinarian veterinarian)
        {
            sut.ControllerContext = new ControllerContext();
            sut.ControllerContext.HttpContext = new DefaultHttpContext();
            sut.ControllerContext.HttpContext.User = new ClaimsPrincipal();
            identityHelperMock.Setup(_ => _.GetLoggedInVeterinarianAsync(It.IsAny<ClaimsIdentity>()))
                .ReturnsAsync(veterinarian);
        }
    }
}
