using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceAWS.Model
{
    internal class AmazonShippingModels
    {
    }

    public class ShippingRequest
    {
        public string ClientReferenceId { get; set; }
        public Address ShipTo { get; set; }
        public Address ShipFrom { get; set; }
        public List<Container> Containers { get; set; }
        public string ServiceType { get; set; }
        public LabelSpecification LabelSpecifications { get; set; }
        public string OrderId { get; set; }
    }

    public class Address
    {
        public string Name { get; set; }
        public string AddressLine1 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class Container
    {
        public string ContainerReferenceId { get; set; }
        public Weight Weight { get; set; }
        public Dimensions Dimensions { get; set; }
    }

    public class Weight
    {
        public double Value { get; set; }  // ✅ Ensure this is a double to avoid null issues
        public string Unit { get; set; } = "kg";  // ✅ Ensure lowercase "kg"
    }

    public class Dimensions
    {
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string Unit { get; set; } = "CM"; // ✅ Ensure uppercase "CM"
    }

    public class LabelSpecification
    {
        public string Format { get; set; } = "PDF";
        public string LabelStockSize { get; set; } = "4x6";
    }

}
