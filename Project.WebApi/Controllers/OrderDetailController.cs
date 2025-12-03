using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Bll.Managers.Concretes;
using Project.Concracts.Models.RequestModels.OrderDetails;
using Project.Concracts.Models.ResponseModels.OrderDetails;
using Project.Entities.Enums;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailManager _orderDetailManager;
        private readonly IMapper _mapper;

        public OrderDetailController(IOrderDetailManager orderDetailManager, IMapper mapper)
        {
            _orderDetailManager = orderDetailManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetailsList()
        {
            var values = await _orderDetailManager.GetAllAsync();
            var response = _mapper.Map<List<OrderDetailResponseModel>>(values);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetail(int id)
        {
            var value = await _orderDetailManager.GetByIdAsync(id);
            return Ok(_mapper.Map<OrderDetailResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailRequestModel model)
        {
            var dto = _mapper.Map<OrderDetailDto>(model);
            await _orderDetailManager.CreateAsync(dto);
            return Ok("Veri ekleme başarılıdır");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrderDetail( UpdateOrderDetailRequestModel model)
        {
            var dto = _mapper.Map<OrderDetailDto>(model);
            await _orderDetailManager.UpdateAsync(dto);
            return Ok("Veri güncelleme başarılıdır");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PacifyOrderDetail(int id)
        {
            var message = await _orderDetailManager.SoftDeleteAsync(id);
            return Ok(message);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            var message = await _orderDetailManager.HardDeleteAsync(id);
            return Ok(message);
        }
    }
}
