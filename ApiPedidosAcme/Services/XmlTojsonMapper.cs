namespace ApiPedidosAcme.Services
{
    using System.Xml.Linq;

    public class XmlTojsonMapper
    {
        public object Convert(string xml)
        {
            var xdoc = XDocument.Parse(xml);
            var codigo = xdoc.Descendants("Codigo").FirstOrDefault()?.Value;
            var mensaje = xdoc.Descendants("Mensaje").FirstOrDefault()?.Value;

            return new
            {
                enviarPedidosRespuesta = new
                {
                    codigoEnvio = codigo,
                    Estado = mensaje
                }
            };
        }
    }
}
