using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veldrid;

namespace SpirEngine
{
    public static class GraphicsDeviceExtensions
    {
        public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage)
            => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage));
        public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage, uint structureByteStride)
            => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage, structureByteStride));
        public static DeviceBuffer CreateBuffer(this GraphicsDevice device, uint sizeInBytes, BufferUsage usage, uint structureByteStride, bool rawBuffer)
            => device.ResourceFactory.CreateBuffer(new BufferDescription(sizeInBytes, usage, structureByteStride, rawBuffer));

        public static ResourceLayout CreateResourceLayout(this GraphicsDevice device, params ResourceLayoutElementDescription[] elements)
            => device.ResourceFactory.CreateResourceLayout(new ResourceLayoutDescription(elements));
        public static ResourceSet CreateResourceSet(this GraphicsDevice device, ResourceLayout layout, params BindableResource[] resources)
            => device.ResourceFactory.CreateResourceSet(new ResourceSetDescription(layout, resources));
    }
}
