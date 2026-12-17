namespace AppsByTAP.BlazorFluentUI.Components.Skeleton
{
    /// <summary>The placeholder shape a Skeleton draws.</summary>
    public enum SkeletonShape
    {
        /// <summary>A block, for images and cards.</summary>
        Rectangle,
        /// <summary>A circle, for avatars and icons. Width sets the diameter.</summary>
        Circle,
        /// <summary>One or more lines of text; see Lines.</summary>
        Text
    }

    /// <summary>How a Skeleton shows that content is loading.</summary>
    public enum SkeletonAnimation
    {
        /// <summary>A highlight sweeps across the shape.</summary>
        Wave,
        /// <summary>The shape fades in and out.</summary>
        Pulse,
        /// <summary>No animation.</summary>
        None
    }
}
