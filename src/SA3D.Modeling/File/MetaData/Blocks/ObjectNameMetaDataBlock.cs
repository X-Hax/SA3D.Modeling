using System.Text.Json.Serialization;

namespace SA3D.Modeling.File.MetaData.Blocks
{
	/// <summary>
	/// Metadata block containing the object name
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public sealed class ObjectNameMetaDataBlock : StringMetaDataBlock
	{
		/// <summary>
		/// Json converter
		/// </summary>
		public class JsonConverter : Base2JsonConverter<ObjectNameMetaDataBlock>
		{
			/// <inheritdoc/>
			protected override bool CheckTypeMatches(MetaDataBlockType key)
			{
				return key == MetaDataBlockType.ObjectName;
			}
		}

		/// <inheritdoc/>
		public override MetaDataBlockType Type => MetaDataBlockType.ObjectName;

		/// <inheritdoc/>
		public override string ToString()
		{
			return $"Object name: {Value}";
		}
	}
}
