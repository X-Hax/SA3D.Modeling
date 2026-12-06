using System.Text.Json.Serialization;

namespace SA3D.Modeling.File.MetaData.Blocks
{
	/// <summary>
	/// Metadata block containing the tool with which the file was created
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public sealed class ToolMetaDataBlock : StringMetaDataBlock
	{
		/// <summary>
		/// Json converter
		/// </summary>
		public class JsonConverter : Base2JsonConverter<ToolMetaDataBlock>
		{
			/// <inheritdoc/>
			protected override bool CheckTypeMatches(MetaDataBlockType key)
			{
				return key == MetaDataBlockType.Tool;
			}
		}

		/// <inheritdoc/>
		public override MetaDataBlockType Type => MetaDataBlockType.Tool;

		/// <inheritdoc/>
		public override string ToString()
		{
			return $"Tool: {Value}";
		}
	}
}
