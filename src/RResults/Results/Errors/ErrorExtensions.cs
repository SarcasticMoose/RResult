using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace RResults.Results.Errors;

/// <summary>Formatting helpers for <see cref="IError"/>.</summary>
public static class ErrorExtensions
{
    private static readonly JsonWriterOptions WriterOptions = new() { Indented = true };

    [ThreadStatic] private static ArrayBufferWriter<byte>? t_buffer;
    [ThreadStatic] private static Utf8JsonWriter? t_writer;
    [ThreadStatic] private static bool t_inUse;

    private const int MaxRetainedBufferSize = 64 * 1024;

    /// <summary>The error as indented JSON, including nested errors.</summary>
    public static string ToReadableString(this IError? error)
    {
        if (error == null) return string.Empty;

        // Re-entrant calls (e.g. an argument's ToString calling ToReadableString) get their own writer.
        if (t_inUse)
        {
            var localBuffer = new ArrayBufferWriter<byte>();
            using var localWriter = new Utf8JsonWriter(localBuffer, WriterOptions);
            WriteError(localWriter, error);
            localWriter.Flush();
            return Encoding.UTF8.GetString(localBuffer.WrittenSpan);
        }

        t_inUse = true;
        try
        {
            var buffer = t_buffer ??= new ArrayBufferWriter<byte>();
            buffer.ResetWrittenCount();

            var writer = t_writer ??= new Utf8JsonWriter(buffer, WriterOptions);
            writer.Reset(buffer);
            WriteError(writer, error);
            writer.Flush();

            var text = Encoding.UTF8.GetString(buffer.WrittenSpan);
            if (buffer.Capacity > MaxRetainedBufferSize)
            {
                t_buffer = null;
                t_writer = null;
            }
            return text;
        }
        finally
        {
            t_inUse = false;
        }
    }

    private static void WriteError(Utf8JsonWriter writer, IError error)
    {
        writer.WriteStartObject();
        writer.WriteString(nameof(IError.Message), error.Message);

        writer.WriteStartObject(nameof(IError.Arguments));
        if (error.Arguments is Dictionary<string, object> arguments)
        {
            foreach (var (key, value) in arguments)
            {
                writer.WritePropertyName(key);
                WriteValue(writer, value);
            }
        }
        else if (error.Arguments.Count > 0)
        {
            foreach (var (key, value) in error.Arguments)
            {
                writer.WritePropertyName(key);
                WriteValue(writer, value);
            }
        }
        writer.WriteEndObject();

        writer.WriteStartArray(nameof(IError.Errors));
        if (error.Errors is IError[] nestedArray)
        {
            foreach (var nested in nestedArray)
            {
                WriteError(writer, nested);
            }
        }
        else if (error.Errors.Count > 0)
        {
            foreach (var nested in error.Errors)
            {
                WriteError(writer, nested);
            }
        }
        writer.WriteEndArray();

        writer.WriteEndObject();
    }

    private static void WriteValue(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null: writer.WriteNullValue(); break;
            case string s: writer.WriteStringValue(s); break;
            case bool b: writer.WriteBooleanValue(b); break;
            case byte n: writer.WriteNumberValue(n); break;
            case sbyte n: writer.WriteNumberValue(n); break;
            case short n: writer.WriteNumberValue(n); break;
            case ushort n: writer.WriteNumberValue(n); break;
            case int n: writer.WriteNumberValue(n); break;
            case uint n: writer.WriteNumberValue(n); break;
            case long n: writer.WriteNumberValue(n); break;
            case ulong n: writer.WriteNumberValue(n); break;
            case float n: writer.WriteNumberValue(n); break;
            case double n: writer.WriteNumberValue(n); break;
            case decimal n: writer.WriteNumberValue(n); break;
            case IError nested: WriteError(writer, nested); break;
            case Guid g: writer.WriteStringValue(g); break;
            case DateTime dt: writer.WriteStringValue(dt); break;
            case DateTimeOffset dto: writer.WriteStringValue(dto); break;
            case ISpanFormattable spanFormattable: WriteSpanFormattable(writer, spanFormattable); break;
            case IFormattable formattable: writer.WriteStringValue(formattable.ToString(null, CultureInfo.InvariantCulture)); break;
            default: writer.WriteStringValue(value.ToString()); break;
        }
    }

    private static void WriteSpanFormattable(Utf8JsonWriter writer, ISpanFormattable formattable)
    {
        Span<char> buffer = stackalloc char[128];
        if (formattable.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture))
        {
            writer.WriteStringValue(buffer[..written]);
        }
        else
        {
            writer.WriteStringValue(formattable.ToString(null, CultureInfo.InvariantCulture));
        }
    }
}
