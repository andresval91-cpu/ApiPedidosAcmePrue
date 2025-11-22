namespace ApiPedidosAcme.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ApiPedidosAcme.Models;
    using ApiPedidosAcme.Services;
        
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        private readonly MapperService _mapper;
        private readonly SoapClient _soapClient;
        private readonly XmlTojsonMapper _xmlMapper;

        public PedidosController(MapperService mapper, SoapClient soapClient, XmlTojsonMapper xmlMapper)
        {
            _mapper = mapper;
            _soapClient = soapClient;
            _xmlMapper = xmlMapper;
        }

        [HttpPost ("enviar")]
        public async Task<IActionResult> EnviarPedido([FromBody] PedidoJson pedidoJson)
        {
            var soapObj = _mapper.JsonToSoap(pedidoJson);


            string xmlRequest = $@"
                <soapenv:Envelope xmlns:soapenv='http://schemas.xmlsoap.org/soap/envelope/'>
                   <soapenv:Header/>
                   <soapenv:Body>
                     <EnvioPedidoAcme>
                        <EnviarPedidoRequest>
                            <Pedido>{soapObj.Pedido}</Pedido>
                            <Cantidad>{soapObj.Cantidad}</Cantidad>
                            <EAN>{soapObj.EAN}</EAN>
                            <Producto>{soapObj.Producto}</Producto>
                            <Cedula>{soapObj.Cedula}</Cedula>
                            <Direccion>{soapObj.Direccion}</Direccion>
                        </EnviarPedidoRequest>
                     </EnvioPedidoAcme>
                   </soapenv:Body>
                </soapenv:Envelope>";

            var xmlResponse = await _soapClient.SendSoapRequestAsync(xmlRequest);

            var jsonResponse = _xmlMapper.Convert(xmlResponse);
            return Ok(jsonResponse);
        }
    }
}
