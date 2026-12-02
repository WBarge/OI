using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OI.Glue.Managers.Order;
using OI.Glue.Models.Orders;
using OI.Service.Controllers;
using OI.Service.Models.Requests;
using System.Reflection;

namespace OI.Service.Tests.ControllerTests;

[TestFixture, Description("Tests for OrdersController")]
public class OrderControllerTests
{
    [Test, Description("Constructor should throw when orderManager is null")]
    public void Constructor_ThrowsWhenOrderManagerIsNull()
    {
        Action act = () => _ = new OrderController(null!, NullLogger<OrderController>.Instance);
        act.Should().Throw<ArgumentNullException>().WithParameterName("orderManager");
    }

    [Test, Description("Constructor should throw when logger is null")]
    public void Constructor_ThrowsWhenLoggerIsNull()
    {
        Mock<IOrderManager> orderManagerMock = new();
        Action act = () => _ = new OrderController(orderManagerMock.Object, null!);
        act.Should().Throw<ArgumentNullException>().WithParameterName("logger");
    }

    [Test, Description("CreateOrder should return 201 Created with the order")]
    public async Task CreateOrder_Returns201CreatedWithOrder()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(Guid.NewGuid());
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        CreateOrder request = new() { CustomerId = Guid.NewGuid() };
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        IActionResult result = await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, request);

        CreatedAtActionResult createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
        createdResult.Value.Should().Be(orderMock.Object);
    }

    [Test, Description("CreateOrder should pass the request to the manager")]
    public async Task CreateOrder_PassesRequestToManager()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(Guid.NewGuid());
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        CreateOrder request = new() { CustomerId = Guid.NewGuid() };
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, request);

        orderManagerMock.Verify(m => m.CreateOrderAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test, Description("CreateOrder should return 201 Created when request is null")]
    public async Task CreateOrder_Returns201CreatedWhenRequestIsNull()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(Guid.NewGuid());
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        IActionResult result = await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, null);

        CreatedAtActionResult createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);
    }

    [Test, Description("CreateOrder should target the CreateOrder action and include the order id as a route value")]
    public async Task CreateOrder_ReturnsCreatedAtActionWithOrderIdRouteValue()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Guid orderId = Guid.NewGuid();
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(orderId);
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        CreateOrder request = new() { CustomerId = Guid.NewGuid() };
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        IActionResult result = await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, request);

        CreatedAtActionResult createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(OrderController.CreateOrder));
        createdResult.RouteValues.Should().NotBeNull();
        createdResult.RouteValues!.ContainsKey("id").Should()
            .BeTrue("the route values should carry the new order's id");
        createdResult.RouteValues["id"].Should().Be(orderId);
    }

    [Test, Description("CreateOrder should pass a null request through to the manager")]
    public async Task CreateOrder_PassesNullRequestToManager()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(Guid.NewGuid());
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, null);

        orderManagerMock.Verify(
            m => m.CreateOrderAsync(It.Is<ICreateOrder?>(r => r == null), It.IsAny<CancellationToken>()), Times.Once,
            "the manager owns null-request defaulting, so the controller must not alter it");
    }

    [Test, Description("CreateOrder should pass the cancellation token to the manager")]
    public async Task CreateOrder_PassesCancellationTokenToManager()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(Guid.NewGuid());
        orderMock.Setup(o => o.OrderNumber).Returns(1000);
        CreateOrder request = new() { CustomerId = Guid.NewGuid() };
        using CancellationTokenSource cts = new();
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder>(), cts.Token))
            .ReturnsAsync(orderMock.Object);

        await sut.CreateOrder(cts.Token, request);

        orderManagerMock.Verify(m => m.CreateOrderAsync(request, cts.Token), Times.Once);
    }

    [Test, Description("CreateOrder should propagate exceptions thrown by the manager")]
    public async Task CreateOrder_PropagatesManagerException()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        CreateOrder request = new() { CustomerId = Guid.NewGuid() };
        orderManagerMock.Setup(m => m.CreateOrderAsync(It.IsAny<ICreateOrder>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("manager failed"));

        Func<Task> act = async () => await sut.CreateOrder(TestContext.CurrentContext.CancellationToken, request);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("manager failed");
    }

    [Test, Description("OrdersController should be decorated with [ApiController]")]
    public void OrdersController_IsDecoratedWithApiController()
    {
        Type controllerType = typeof(OrderController);

        ApiControllerAttribute? attribute = controllerType.GetCustomAttribute<ApiControllerAttribute>();

        attribute.Should().NotBeNull("[ApiController] enables automatic model validation and binding behavior");
    }

    [Test, Description("OrdersController should be routed at api/[controller]")]
    public void OrdersController_HasExpectedRouteTemplate()
    {
        Type controllerType = typeof(OrderController);

        RouteAttribute? attribute = controllerType.GetCustomAttribute<RouteAttribute>();

        attribute.Should().NotBeNull();
        attribute!.Template.Should().Be("api/[controller]");
    }

    [Test, Description("CreateOrder should be exposed as an HTTP POST endpoint")]
    public void CreateOrder_IsDecoratedWithHttpPost()
    {
        MethodInfo? method = typeof(OrderController).GetMethod(nameof(OrderController.CreateOrder));

        method.Should().NotBeNull();
        method!.GetCustomAttribute<HttpPostAttribute>().Should().NotBeNull("creating an order must be a POST");
    }

    [Test, Description("GetOrderAsync should return 200 OK with the order")]
    public async Task GetOrderAsync_Returns200OkWithOrder()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Guid orderId = Guid.NewGuid();
        Mock<IOrder> orderMock = new();
        orderMock.Setup(o => o.Id).Returns(orderId);
        orderManagerMock.Setup(m => m.GetOrderByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderMock.Object);

        IActionResult result = await sut.GetOrderAsync(orderId, TestContext.CurrentContext.CancellationToken);

        OkObjectResult okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(StatusCodes.Status200OK);
        okResult.Value.Should().Be(orderMock.Object);
    }

    [Test, Description("GetOrderAsync should pass the id and cancellation token to the manager")]
    public async Task GetOrderAsync_PassesIdAndCancellationTokenToManager()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        Guid orderId = Guid.NewGuid();
        using CancellationTokenSource cts = new();

        await sut.GetOrderAsync(orderId, cts.Token);

        orderManagerMock.Verify(m => m.GetOrderByIdAsync(orderId, cts.Token), Times.Once);
    }

    [Test, Description("GetOrderAsync should propagate exceptions thrown by the manager")]
    public async Task GetOrderAsync_PropagatesManagerException()
    {
        Mock<IOrderManager> orderManagerMock = new();
        OrderController sut = new(orderManagerMock.Object, NullLogger<OrderController>.Instance);
        orderManagerMock.Setup(m => m.GetOrderByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("manager failed"));

        Func<Task> act = async () => await sut.GetOrderAsync(Guid.NewGuid(), TestContext.CurrentContext.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("manager failed");
    }

    [Test, Description("GetOrderAsync should be exposed as an HTTP GET endpoint that takes a guid id in the route")]
    public void GetOrderAsync_IsDecoratedWithHttpGetForGuidId()
    {
        MethodInfo? method = typeof(OrderController).GetMethod(nameof(OrderController.GetOrderAsync));

        method.Should().NotBeNull();
        HttpGetAttribute? attribute = method!.GetCustomAttribute<HttpGetAttribute>();
        attribute.Should().NotBeNull("reading an order must be a GET");
        attribute!.Template.Should().Be("{id:guid}", "the order is identified by its id in the route, and only a guid can match");
    }
}
