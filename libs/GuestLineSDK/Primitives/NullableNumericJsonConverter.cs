// This work is licensed under the terms of the MIT license.
// For a copy, see <https://opensource.org/licenses/MIT>.

namespace GuestLineSDK.Primitives;

using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Provides a <see cref="JsonConverterFactory"/> that handles nullable numeric values
/// when GuestLine sends an empty string, a numeric string, or a JSON number.
/// </summary>
public sealed class NullableNumericJsonConverterFactory : JsonConverterFactory
{
	/// <inheritdoc/>
	public override bool CanConvert(Type typeToConvert)
	{
		Type? underlying = Nullable.GetUnderlyingType(typeToConvert);
		return underlying is not null && IsSupported(underlying);
	}

	/// <inheritdoc/>
	public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
	{
		Type underlying = Nullable.GetUnderlyingType(typeToConvert)!;
		Type converterType = typeof(NullableNumericJsonConverter<>).MakeGenericType(underlying);
		return (JsonConverter)Activator.CreateInstance(converterType)!;
	}

	static bool IsSupported(Type type)
	{
		return type == typeof(byte)
			|| type == typeof(sbyte)
			|| type == typeof(short)
			|| type == typeof(ushort)
			|| type == typeof(int)
			|| type == typeof(uint)
			|| type == typeof(long)
			|| type == typeof(ulong)
			|| type == typeof(float)
			|| type == typeof(double)
			|| type == typeof(decimal);
	}
}

/// <summary>
/// Converts a nullable numeric value from JSON, treating empty or whitespace strings as null.
/// </summary>
/// <typeparam name="T">The underlying numeric type.</typeparam>
public sealed class NullableNumericJsonConverter<T> : JsonConverter<T?>
	where T : struct
{
	/// <inheritdoc/>
	public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null)
		{
			return null;
		}

		if (reader.TokenType == JsonTokenType.String)
		{
			string? value = reader.GetString();
			if (value is null || string.IsNullOrWhiteSpace(value))
			{
				return null;
			}

			if (TryParse(value, out T parsed))
			{
				return parsed;
			}

			throw new JsonException($"Unable to convert \"{value}\" to {typeof(T?).FullName}.");
		}

		if (reader.TokenType == JsonTokenType.Number)
		{
			if (TryGetNumber(ref reader, out T parsed))
			{
				return parsed;
			}

			throw new JsonException($"Unable to convert the JSON number to {typeof(T?).FullName}.");
		}

		throw new JsonException($"Unexpected token {reader.TokenType} when parsing {typeof(T?).FullName}.");
	}

	/// <inheritdoc/>
	public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
	{
		if (value is null)
		{
			writer.WriteNullValue();
			return;
		}

		WriteNumber(writer, value.Value);
	}

	static bool IsIntegerType =>
		typeof(T) == typeof(byte)
		|| typeof(T) == typeof(sbyte)
		|| typeof(T) == typeof(short)
		|| typeof(T) == typeof(ushort)
		|| typeof(T) == typeof(int)
		|| typeof(T) == typeof(uint)
		|| typeof(T) == typeof(long)
		|| typeof(T) == typeof(ulong);

	static bool TryParse(string value, out T parsed)
	{
		parsed = default;

		if (IsIntegerType)
		{
			if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal number)
				&& number == decimal.Truncate(number))
			{
				try
				{
					parsed = (T)Convert.ChangeType(number, typeof(T), CultureInfo.InvariantCulture);
					return true;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
			}

			return false;
		}

		try
		{
			parsed = (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
			return true;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (InvalidCastException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
	}

	static bool TryGetNumber(ref Utf8JsonReader reader, out T parsed)
	{
		parsed = default;

		if (IsIntegerType)
		{
			if (reader.TryGetDecimal(out decimal number) && number == decimal.Truncate(number))
			{
				try
				{
					parsed = (T)Convert.ChangeType(number, typeof(T), CultureInfo.InvariantCulture);
					return true;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
			}

			return false;
		}

		if (typeof(T) == typeof(decimal) && reader.TryGetDecimal(out decimal decimalValue))
		{
			parsed = (T)(object)decimalValue;
			return true;
		}

		if (typeof(T) == typeof(double) && reader.TryGetDouble(out double doubleValue))
		{
			parsed = (T)(object)doubleValue;
			return true;
		}

		if (typeof(T) == typeof(float) && reader.TryGetSingle(out float floatValue))
		{
			parsed = (T)(object)floatValue;
			return true;
		}

		return false;
	}

	static void WriteNumber(Utf8JsonWriter writer, T value)
	{
		if (typeof(T) == typeof(byte))
		{
			writer.WriteNumberValue((byte)(object)value);
		}
		else if (typeof(T) == typeof(sbyte))
		{
			writer.WriteNumberValue((sbyte)(object)value);
		}
		else if (typeof(T) == typeof(short))
		{
			writer.WriteNumberValue((short)(object)value);
		}
		else if (typeof(T) == typeof(ushort))
		{
			writer.WriteNumberValue((ushort)(object)value);
		}
		else if (typeof(T) == typeof(int))
		{
			writer.WriteNumberValue((int)(object)value);
		}
		else if (typeof(T) == typeof(uint))
		{
			writer.WriteNumberValue((uint)(object)value);
		}
		else if (typeof(T) == typeof(long))
		{
			writer.WriteNumberValue((long)(object)value);
		}
		else if (typeof(T) == typeof(ulong))
		{
			writer.WriteNumberValue((ulong)(object)value);
		}
		else if (typeof(T) == typeof(float))
		{
			writer.WriteNumberValue((float)(object)value);
		}
		else if (typeof(T) == typeof(double))
		{
			writer.WriteNumberValue((double)(object)value);
		}
		else if (typeof(T) == typeof(decimal))
		{
			writer.WriteNumberValue((decimal)(object)value);
		}
		else
		{
			throw new JsonException($"Unsupported numeric type {typeof(T).FullName}.");
		}
	}
}
