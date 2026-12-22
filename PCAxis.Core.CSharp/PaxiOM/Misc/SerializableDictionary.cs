using System.Collections.Generic;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace PCAxis.Paxiom
{
    [XmlRoot("dictionary")]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
    {
        #region IXmlSerializable Members
        /// <summary>
        /// Always return Nothing
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public System.Xml.Schema.XmlSchema GetSchema()
        {
            return null;
        }

        /// <summary>
        /// Read xml
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks></remarks>
        public void ReadXml(System.Xml.XmlReader reader)
        {
            var keySerializer = new XmlSerializer(typeof(TKey));
            var valueSerializer = new XmlSerializer(typeof(TValue));
            bool wasEmpty = reader.IsEmptyElement;

            reader.Read();

            if (wasEmpty)
            {
                return;
            }

            while (reader.NodeType != System.Xml.XmlNodeType.EndElement)
            {

                reader.ReadStartElement("item");
                reader.ReadStartElement("key");

                TKey key = Conversions.ToGenericParameter<TKey>(keySerializer.Deserialize(reader));

                reader.ReadEndElement();
                reader.ReadStartElement("value");

                TValue value = Conversions.ToGenericParameter<TValue>(valueSerializer.Deserialize(reader));

                reader.ReadEndElement();
                Add(key, value);

                reader.ReadEndElement();
                reader.MoveToContent();
            }

            reader.ReadEndElement();
        }

        /// <summary>
        /// Write xml
        /// </summary>
        /// <param name="writer"></param>
        /// <remarks></remarks>
        public void WriteXml(System.Xml.XmlWriter writer)
        {
            var keySerializer = new XmlSerializer(typeof(TKey));
            var valueSerializer = new XmlSerializer(typeof(TValue));

            foreach (TKey key in Keys)
            {
                writer.WriteStartElement("item");
                writer.WriteStartElement("key");
                keySerializer.Serialize(writer, key);

                writer.WriteEndElement();
                writer.WriteStartElement("value");

                object value = this[key];

                valueSerializer.Serialize(writer, value);

                writer.WriteEndElement();
                writer.WriteEndElement();
            }
        }
        #endregion
    }

}