// This work is licensed under the terms of the MIT license.
// For a copy, see <https://opensource.org/licenses/MIT>.

namespace GuestLineSDK.Tests;

using System.Text.Json;
using GuestLineSDK.Primitives;
using Xunit;

/// <summary>
/// Provides tests for <see cref="NullableNumericJsonConverter{T}"/>.
/// </summary>
public class NullableNumericJsonConverterTests
{
	static readonly JsonSerializerOptions Options = CreateOptions();

	static JsonSerializerOptions CreateOptions()
	{
		JsonSerializerOptions options = new()
		{
			NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
		};
		options.Converters.Add(new NullableNumericJsonConverterFactory());
		return options;
	}

	[Theory]
	[InlineData("null", null)]
	[InlineData("\"\"", null)]
	[InlineData("\" \"", null)]
	[InlineData("\"3\"", 3)]
	[InlineData("3", 3)]
	[InlineData("\"3.0\"", 3)]
	[InlineData("3.0", 3)]
	public void Int32_Parses_Empty_String_And_Numeric_Values(string json, int? expected)
	{
		int? result = JsonSerializer.Deserialize<int?>(json, Options);

		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData("\"298.0\"", 298.0)]
	[InlineData("\"649\"", 649.0)]
	[InlineData("214.0", 214.0)]
	[InlineData("\"\"", null)]
	[InlineData("null", null)]
	public void Decimal_Parses_String_Number_And_Empty_Values(string json, double? expected)
	{
		decimal? result = JsonSerializer.Deserialize<decimal?>(json, Options);

		Assert.Equal(expected is null ? null : (decimal?)Convert.ToDecimal(expected.Value), result);
	}

	[Fact]
	public void Int32_Throws_For_Non_Numeric_String()
	{
		JsonException exception = Assert.Throws<JsonException>(
			() => JsonSerializer.Deserialize<int?>("\"abc\"", Options));

		Assert.Contains("Unable to convert \"abc\"", exception.Message);
	}

	[Fact]
	public void Int32_Throws_For_Fractional_String()
	{
		Assert.Throws<JsonException>(
			() => JsonSerializer.Deserialize<int?>("\"3.5\"", Options));
	}

	[Fact]
	public void Int32_Throws_For_Boolean_Token()
	{
		JsonException exception = Assert.Throws<JsonException>(
			() => JsonSerializer.Deserialize<int?>("true", Options));

		Assert.Contains("Unexpected token", exception.Message);
	}

	[Fact]
	public void Factory_Does_Not_Claim_Non_Nullable_Types()
	{
		NullableNumericJsonConverterFactory factory = new();

		Assert.False(factory.CanConvert(typeof(int)));
		Assert.True(factory.CanConvert(typeof(int?)));
		Assert.True(factory.CanConvert(typeof(decimal?)));
		Assert.False(factory.CanConvert(typeof(string)));
	}
}
