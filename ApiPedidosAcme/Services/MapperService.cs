namespace ApiPedidosAcme.Services
{
    using ApiPedidosAcme.Models;
    public class MapperService
    {
        public PedidoSoap JsonToSoap(PedidoJson json)
        {
            return new PedidoSoap
            {
                Pedido = json.numPedido,
                Cantidad = int.Parse(json.cantidadPedido),
                EAN = json.codigoEAN,
                Producto = json.nombreProducto,
                Cedula = json.numDocumento,
                Direccion = json.direccion
            };            
        }
    }
}
