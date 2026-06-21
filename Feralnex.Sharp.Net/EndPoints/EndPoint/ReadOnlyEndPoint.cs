using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class ReadOnlyEndPoint
    {
        #region Platform specific information

        protected virtual int AddressFamilyOffset => EndPoint.Platform.AddressFamilyOffset;
        protected unsafe byte* Content => (byte*)_pointer;

        public virtual int MinimumSize => EndPoint.Platform.MinimumSize;
        public virtual int ContentAccessPosition => EndPoint.Platform.ContentAccessPosition;

        #endregion Platform specific information

        private static readonly ConcurrentDictionary<nint, WeakReference<ReadOnlyEndPoint>> _reverseCache;

        protected static ConcurrentDictionary<object, ReadOnlyEndPoint> EndPointCache { get; set; }

        private readonly nint _pointer;

        public int Size { get; }
        public unsafe ushort AddressFamily
        {
            get => Pointer.DangerousToUInt16(Content, AddressFamilyOffset);
            private set => Pointer.DangerousInsert(Content, AddressFamilyOffset, value);
        }

        public unsafe byte this[int index]
        {
            get => Content[ContentAccessPosition + index];
            private set => Content[ContentAccessPosition + index] = value;
        }

        public static implicit operator ReadOnlyEndPoint(nint pointer)
        {
            WeakReference<ReadOnlyEndPoint>? endPointReference = default;
            ReadOnlyEndPoint? endPoint = default;

            if (!_reverseCache.TryGetValue(pointer, out endPointReference)
                || !endPointReference!.TryGetTarget(out endPoint))
            {
                throw new InvalidCastException();
            }

            return endPoint!;
        }

        public static implicit operator nint(ReadOnlyEndPoint endPoint)
            => endPoint._pointer;

        protected ReadOnlyEndPoint() : this(Enums.AddressFamily.Unspecified) { }

        public unsafe ReadOnlyEndPoint(ushort addressFamily)
        {
            WeakReference<ReadOnlyEndPoint> endPointReference = new WeakReference<ReadOnlyEndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)MinimumSize);

            Size = MinimumSize;
            AddressFamily = addressFamily;

            _reverseCache.TryAdd(_pointer, endPointReference);
            EndPointCache.TryAdd(this, this);
        }

        public unsafe ReadOnlyEndPoint(ushort addressFamily, ReadOnlySpan<byte> content)
        {
            int size = content.Length + sizeof(ushort);
            WeakReference<ReadOnlyEndPoint> endPointReference = new WeakReference<ReadOnlyEndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)size);

            Span<byte> span = new Span<byte>(Content + ContentAccessPosition, size);
            content.CopyTo(span);

            Size = content.Length;
            AddressFamily = addressFamily;

            _reverseCache.TryAdd(_pointer, endPointReference);
            EndPointCache.TryAdd(this, this);
        }

        public unsafe ReadOnlyEndPoint(EndPoint endPoint)
        {
            int size = endPoint.Size;
            nint endPointPointer = endPoint;
            WeakReference<ReadOnlyEndPoint> endPointReference = new WeakReference<ReadOnlyEndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)size);

            Buffer.MemoryCopy((byte*)endPointPointer, Content, size, size);

            Size = size;
            AddressFamily = endPoint.AddressFamily;

            _reverseCache.TryAdd(_pointer, endPointReference);
            EndPointCache.TryAdd(this, this);
        }

        static ReadOnlyEndPoint()
        {
            _reverseCache = new ConcurrentDictionary<nint, WeakReference<ReadOnlyEndPoint>>();

            EndPointCache = new ConcurrentDictionary<object, ReadOnlyEndPoint>();
        }

        unsafe ~ReadOnlyEndPoint()
        {
            _reverseCache.TryRemove(_pointer, out _);

            NativeMemory.Free(Content);
        }

        public static ReadOnlyEndPoint GetOrAdd(EndPoint endPoint)
            => EndPointCache.GetOrAdd(endPoint, OnMissingEndPoint);

        public bool TryCache(out ReadOnlyEndPoint? cachedEndPoint)
        {
            if (EndPointCache.TryGetValue(this, out cachedEndPoint))
                return false;

            if (EndPointCache.TryAdd(this, this))
                cachedEndPoint = this;
            else
                cachedEndPoint = EndPointCache[this];

            return true;
        }

        public override unsafe bool Equals(object? other)
        {
            if (other is EndPoint endPoint)
            {
                nint pointer = endPoint;
                Span<byte> content = new Span<byte>(Content, Size);
                Span<byte> otherContent = new Span<byte>((byte*)pointer, endPoint.Size);

                return content.SequenceEqual(otherContent);
            }
            if (other is ReadOnlyEndPoint readonlyEndPoint)
            {
                Span<byte> content = new Span<byte>(Content, Size);
                Span<byte> otherContent = new Span<byte>(readonlyEndPoint.Content, readonlyEndPoint.Size);

                return content.SequenceEqual(otherContent);
            }

            return false;
        }

        public override unsafe int GetHashCode()
        {
            Span<byte> content = new Span<byte>(Content, Size);
            HashCode hashCode = new HashCode();
            hashCode.Add(Size);
            hashCode.AddBytes(content);

            return hashCode.ToHashCode();
        }

        private static ConcurrentKeyedPool<int, ReadOnlyEndPoint> OnMissingPool()
            => new ConcurrentKeyedPool<int, ReadOnlyEndPoint>();

        private static ReadOnlyEndPoint OnMissingEndPoint(object key)
        {
            EndPoint endPoint = Unsafe.As<EndPoint>(key);

            return endPoint.ToReadOnly();
        }
    }
}