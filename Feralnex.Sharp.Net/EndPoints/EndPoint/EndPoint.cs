using Feralnex.Sharp.Collections;
using Feralnex.Sharp.Helpers;
using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Net.EndPoints
{
    public partial class EndPoint
    {
        #region Platform specific information

        protected virtual int AddressFamilyOffset => Platform.AddressFamilyOffset;
        protected unsafe byte* Content => (byte*)_pointer;

        public virtual int MinimumSize => Platform.MinimumSize;
        public virtual int ContentAccessPosition => Platform.ContentAccessPosition;

        #endregion Platform specific information

        private static readonly IKeyedPool<int, EndPoint> _pool;
        private static readonly ConcurrentDictionary<nint, WeakReference<EndPoint>> _reverseCache;

        private readonly nint _pointer;

        public int Size { get; set; }
        public unsafe ushort AddressFamily
        {
            get => Pointer.DangerousToUInt16(Content, AddressFamilyOffset);
            private set => Pointer.DangerousInsert(Content, AddressFamilyOffset, value);
        }

        public unsafe byte this[int index]
        {
            get => Content[ContentAccessPosition + index];
            set => Content[ContentAccessPosition + index] = value;
        }

        public static implicit operator EndPoint(nint pointer)
        {
            WeakReference<EndPoint>? endPointReference = default;
            EndPoint? endPoint = default;

            if (!_reverseCache.TryGetValue(pointer, out endPointReference)
                || !endPointReference!.TryGetTarget(out endPoint))
            {
                throw new InvalidCastException();
            }

            return endPoint!;
        }

        public static implicit operator nint(EndPoint endPoint)
            => endPoint._pointer;

        public static implicit operator ReadOnlyEndPoint(EndPoint endPoint)
            => ReadOnlyEndPoint.GetOrAdd(endPoint);

        public EndPoint() : this(Enums.AddressFamily.Unspecified) { }

        public unsafe EndPoint(ushort addressFamily)
        {
            WeakReference<EndPoint> endPointReference = new WeakReference<EndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)MinimumSize);

            _reverseCache.TryAdd(_pointer, endPointReference);

            Size = MinimumSize;
            AddressFamily = addressFamily;
        }

        public unsafe EndPoint(ushort addressFamily, int size)
        {
            WeakReference<EndPoint> endPointReference = new WeakReference<EndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)size);

            _reverseCache.TryAdd(_pointer, endPointReference);

            Size = size;
            AddressFamily = addressFamily;
        }

        public unsafe EndPoint(ushort addressFamily, ReadOnlySpan<byte> content)
        {
            int size = content.Length + sizeof(ushort);
            WeakReference<EndPoint> endPointReference = new WeakReference<EndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)size);

            _reverseCache.TryAdd(_pointer, endPointReference);

            Span<byte> span = new Span<byte>(Content + ContentAccessPosition, size);

            content.CopyTo(span);

            Size = content.Length;
            AddressFamily = addressFamily;
        }

        public unsafe EndPoint(ReadOnlyEndPoint endPoint)
        {
            int length = endPoint.Size;
            nint endPointPointer = endPoint;
            WeakReference<EndPoint> endPointReference = new WeakReference<EndPoint>(this);

            _pointer = (nint)NativeMemory.AllocZeroed((nuint)length);

            Buffer.MemoryCopy((byte*)endPointPointer, Content, length, length);

            _reverseCache.TryAdd(_pointer, endPointReference);

            Size = length;
            AddressFamily = endPoint.AddressFamily;
        }

        static EndPoint()
        {
            _pool = KeyedPools.GetOrAdd(OnPoolMissing);
            _reverseCache = new ConcurrentDictionary<nint, WeakReference<EndPoint>>();
        }

        unsafe ~EndPoint()
        {
            _reverseCache.TryRemove(_pointer, out _);

            NativeMemory.Free(Content);
        }

        public static EndPoint Acquire(int size)
            => _pool.Acquire(size, OnEndPointMissing);

        public virtual void Release()
            => _pool.Release(Size, this);

        public override unsafe bool Equals(object? other)
        {
            if (other is EndPoint endPoint)
            {
                Span<byte> content = new Span<byte>(Content, Size);
                Span<byte> otherContent = new Span<byte>(endPoint.Content, endPoint.Size);

                return content.SequenceEqual(otherContent);
            }
            if (other is ReadOnlyEndPoint readonlyEndPoint)
            {
                nint pointer = readonlyEndPoint;
                Span<byte> content = new Span<byte>(Content, Size);
                Span<byte> otherContent = new Span<byte>((byte*)pointer, readonlyEndPoint.Size);

                return content.SequenceEqual(otherContent);
            }

            return false;
        }

        public override unsafe int GetHashCode()
        {
            Span<byte> content = new Span<byte>(Content, Size);
            HashCode hashCode = new HashCode();
            hashCode.Add(MinimumSize);
            hashCode.AddBytes(content);

            return hashCode.ToHashCode();
        }

        public virtual ReadOnlyEndPoint ToReadOnly()
            => new ReadOnlyEndPoint(this);

        private static ConcurrentKeyedPool<int, EndPoint> OnPoolMissing()
            => new ConcurrentKeyedPool<int, EndPoint>();

        private static EndPoint OnEndPointMissing(int key)
            => new EndPoint(key);
    }
}