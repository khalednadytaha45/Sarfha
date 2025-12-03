using Sarfha.Core.Entities.OrderAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Specification
{
    public class OrderByPaymentIntentIdSpecification:BaseSpecification<Order>
    {
        public OrderByPaymentIntentIdSpecification(string paymentIntent)
       : base(O => O.PaymentIntentId == paymentIntent)
        { }
    }
}
