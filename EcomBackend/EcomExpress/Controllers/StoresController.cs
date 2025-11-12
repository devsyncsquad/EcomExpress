using EcomExpress.Model;
using EcomExpress.Model.Stores;
using EcomExpress.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcomExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoresController : ControllerBase
    {
        private readonly IStore _storeService;

        public StoresController(IStore storeService)
        {
            _storeService = storeService;
        }

        [HttpGet("GetStoreslist")]
        public ActionResult<ServiceResponse<List<Store>>> GetStores()
        {
            var response = new ServiceResponse<List<Store>>();

            try
            {
                var stores = _storeService.GetStores();
                if (stores == null || !stores.Any())
                {
                    response.Message = "No stores found.";
                    response.Success = false;
                    response.Result = null;
                    return NotFound(response);
                }

                response.Message = "Stores fetched successfully.";
                response.Success = true;
                response.Result = stores.ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "An error occurred while fetching stores.";
                response.Success = false;
                response.Result = null;
                return StatusCode(500, response);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStore(int id)
        {
            try
            {
                var store = _storeService.GetStoreById(id);
                if (store == null)
                {
                    return NotFound(new { Message = "Store not found." });
                }

                return Ok(store);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "An error occurred while fetching the store.", Details = ex.Message });
            }
        }

        [HttpPost("saveStore")]
        public async Task<ActionResult<ServiceResponse<string>>> SaveStoreAsync([FromBody] Store store)
        {
            var response = new ServiceResponse<string>();

            try
            {
                if (store == null)
                {
                    response.Message = "Invalid store data.";
                    response.Success = false;
                    return BadRequest(response);
                }

                bool result;
                if (store.StoreId == 0)
                {
                    store.CreatedAt = DateTime.Now;
                    result = _storeService.AddStore(store);
                    response.Message = result ? "Store added successfully." : "Failed to add store.";
                }
                else
                {
                    store.UpdatedAt = DateTime.Now;
                    result = _storeService.UpdateStore(store);
                    response.Message = result ? "Store updated successfully." : "Failed to update store.";
                }

                response.Success = result;
                response.Result = result ? "Success" : null;

                if (!result)
                    return StatusCode(500, response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "An error occurred while saving the store.";
                response.Success = false;
                response.Result = null;
                return StatusCode(500, response);
            }
        }

        [HttpDelete("delete/{id}")]
        public ActionResult<ServiceResponse<string>> DeleteStore(int id)
        {
            var response = new ServiceResponse<string>();

            try
            {
                var result = _storeService.DeleteStore(id);
                if (!result)
                {
                    response.Message = "Store not found or could not be deleted.";
                    response.Success = false;
                    response.Result = null;
                    return NotFound(response);
                }

                response.Message = "Store deleted successfully.";
                response.Success = true;
                response.Result = "Success";

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "An error occurred while deleting the store.";
                response.Success = false;
                response.Result = null;
                return StatusCode(500, response);
            }
        }
    }
}
