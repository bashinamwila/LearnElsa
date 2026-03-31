using System;
using System.Text.Json;
using System.Reflection;
using System.Collections.Generic;
using Csla;
using Microsoft.Extensions.Logging;

namespace LearnElsa.BusinessLibrary
{
    public static class JsonCslaMapper
    {
        public static void Map(string json, IBusinessBase businessObject) => Map(json, businessObject, null);

        public static void Map(string json, IBusinessBase businessObject, ILogger? logger = null)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            
            // Handle Elsa/Form.io "data" wrapper if present
            var dataNode = root;
            if (root.TryGetProperty("data", out var dNode)) 
                dataNode = dNode;

            logger?.LogDebug("Mapping JSON to {Type}. JSON: {Json}", businessObject.GetType().Name, dataNode.GetRawText());

            var properties = businessObject.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            
            foreach (var prop in properties)
            {
                // We only want to map properties that have a public setter
                if (!prop.CanWrite || prop.GetSetMethod() == null) continue;

                if (TryGetJsonProperty(dataNode, prop.Name, out var jsonProp))
                {
                    try
                    {
                        var value = ConvertValue(jsonProp, prop.PropertyType);
                        logger?.LogDebug("Setting property {Name} to {Value}", prop.Name, value);
                        prop.SetValue(businessObject, value);
                    }
                    catch (Exception ex)
                    {
                        logger?.LogWarning(ex, "Failed to convert or set property {Name}", prop.Name);
                    }
                }
                else
                {
                    logger?.LogTrace("Property {Name} not found in JSON", prop.Name);
                }
            }
        }

        public static bool TryGetJsonProperty(JsonElement element, string name, out JsonElement value)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                value = default;
                return false;
            }

            if (element.TryGetProperty(name, out value)) return true;

            // Case-insensitive search
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = prop.Value;
                    return true;
                }
            }
            return false;
        }

        private static object? ConvertValue(JsonElement element, Type targetType)
        {
            if (element.ValueKind == JsonValueKind.Null || element.ValueKind == JsonValueKind.Undefined) 
                return null;

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType == typeof(string)) return element.GetString();
            if (underlyingType == typeof(int))
            {
                if (element.ValueKind == JsonValueKind.Number) return element.GetInt32();
                if (element.ValueKind == JsonValueKind.String && int.TryParse(element.GetString(), out var i)) return i;
            }
            if (underlyingType == typeof(long))
            {
                if (element.ValueKind == JsonValueKind.Number) return element.GetInt64();
                if (element.ValueKind == JsonValueKind.String && long.TryParse(element.GetString(), out var l)) return l;
            }
            if (underlyingType == typeof(decimal))
            {
                if (element.ValueKind == JsonValueKind.Number) return element.GetDecimal();
                if (element.ValueKind == JsonValueKind.String && decimal.TryParse(element.GetString(), out var d)) return d;
            }
            if (underlyingType == typeof(double))
            {
                if (element.ValueKind == JsonValueKind.Number) return element.GetDouble();
                if (element.ValueKind == JsonValueKind.String && double.TryParse(element.GetString(), out var d)) return d;
            }
            if (underlyingType == typeof(bool))
            {
                if (element.ValueKind == JsonValueKind.True) return true;
                if (element.ValueKind == JsonValueKind.False) return false;
                if (element.ValueKind == JsonValueKind.String && bool.TryParse(element.GetString(), out var b)) return b;
            }
            if (underlyingType == typeof(Guid))
            {
                if (element.ValueKind == JsonValueKind.String && Guid.TryParse(element.GetString(), out var g)) return g;
            }
            if (underlyingType == typeof(DateTime)) return element.GetDateTime();
            if (underlyingType == typeof(DateTimeOffset)) return element.GetDateTimeOffset();

            return null;
        }
    }
}
