using FastFood.BLL.Address;
using FastFood.BLL.Customer;
using FastFood.BLL.DTOS;
using FastFood.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FastFood.UI.Controllers
{
    public class AddressController : Controller
    {
        private readonly IAddressService _addressService;
        private readonly ICustomerService _customerService;

        public AddressController(IAddressService addressService,ICustomerService customerService)
        {
            _addressService = addressService;
            _customerService = customerService;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var customerDto = await _customerService.GetByUserIdAsync(userId);
            if (customerDto == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var addresses = await _addressService.GetAddressesByCustomerIdAsync(customerDto.Id);

            var viewModel = addresses.Select(a => new AddressViewModel
            {
                Id = a.Id,
                ReceiverName = a.ReceiverName,
                Phonenumber = a.Phonenumber,
                FullAddress = a.FullAddress,
                Location = a.Location,
                IsDefault = a.IsDefault
            }).ToList();

            return View(viewModel);
        }
        public IActionResult AddAddress()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(CreateAddressDTO dto)
        {
            ModelState.Remove("CustomerId");
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var customerDto = await _customerService.GetByUserIdAsync(userId);
            if (customerDto == null)
            {
                return RedirectToAction("Login", "Account");
            }

            dto.CustomerId = customerDto.Id; // gán CustomerId thật
            await _addressService.CreateAddressAsync(dto);

            TempData["SuccessMessage"] = "Thêm địa chỉ thành công!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditAddress(int id)
        {
            var address = await _addressService.GetAddressByIdAsync(id);
            if (address == null) return NotFound();

            var dto = new UpdateAddressDTO
            {
                Id = address.Id,
                ReceiverName = address.ReceiverName,
                Phonenumber = address.Phonenumber,
                FullAddress = address.FullAddress,
                Location = address.Location,
                IsDefault = address.IsDefault
            };

            return View(dto);
        }

        // POST: /Address/EditAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAddress(UpdateAddressDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _addressService.UpdateAddressAsync(dto);
            TempData["SuccessMessage"] = "Cập nhật địa chỉ thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Address/DeleteAddress/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            await _addressService.DeleteAddressAsync(id);
            TempData["SuccessMessage"] = "Xóa địa chỉ thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Address/SetDefaultAddress/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var customerDto = await _customerService.GetByUserIdAsync(userId);
            if (customerDto == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var addresses = await _addressService.GetAddressesByCustomerIdAsync(customerDto.Id);

            // bỏ mặc định các địa chỉ khác
            foreach (var addr in addresses)
            {
                if (addr.IsDefault && addr.Id != id)
                {
                    var updateDto = new UpdateAddressDTO
                    {
                        Id = addr.Id,
                        ReceiverName = addr.ReceiverName,
                        Phonenumber = addr.Phonenumber,
                        FullAddress = addr.FullAddress,
                        Location = addr.Location,
                        IsDefault = false
                    };
                    await _addressService.UpdateAddressAsync(updateDto);
                }
            }

            // đặt mặc định cho địa chỉ được chọn
            var selected = await _addressService.GetAddressByIdAsync(id);
            if (selected != null)
            {
                var updateDto = new UpdateAddressDTO
                {
                    Id = selected.Id,
                    ReceiverName = selected.ReceiverName,
                    Phonenumber = selected.Phonenumber,
                    FullAddress = selected.FullAddress,
                    Location = selected.Location,
                    IsDefault = true
                };
                await _addressService.UpdateAddressAsync(updateDto);
            }

            TempData["SuccessMessage"] = "Đặt địa chỉ mặc định thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}

