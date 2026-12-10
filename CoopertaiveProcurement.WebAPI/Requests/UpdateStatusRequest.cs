using CoopertaiveProcurement.Core.Models;

namespace CoopertaiveProcurement.WebAPI.Requests
{
    public class UpdateStatusRequest
    {
        public OrderStatus Status { get; set; }
    }
}
