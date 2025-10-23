using Presentation.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Services.Status;

public interface IStatusRequestService
{
    Task<RequestResponse> StatusProduct(StatusProductModel product);
}
