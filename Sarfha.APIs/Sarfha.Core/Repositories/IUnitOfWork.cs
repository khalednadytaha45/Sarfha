using Sarfha.Core.Entities;
using Sarfha.Core.Entities.OrderAggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Repositories
{
    public interface IUnitOfWork: IDisposable
    {

       IGenericRepo<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        Task<int> Complete();
        //IGenericRepo<Product> productRepository();
        //IGenericRepo<ProductBrand> productBrandRepository();
        //IGenericRepo<ProductType> productTypeRepository();

        //IGenericRepo<Order> orderRepository();
        //IGenericRepo<OrderItem> orderItemRepository();
        //IGenericRepo<DeliveryMethod> deliveryMethodRepository();



    }
}
