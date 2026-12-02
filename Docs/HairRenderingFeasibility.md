
# Hair Rendering Feasibility Experiment

Related issue: #10
Project: Sleeping Giant Incremental Shaving Game
Engine: Unity 6 HDRP
Target platform: Windows PC

## Objective
Evaluate the performance of mesh-based hair rendering at
different densities to determine whether the approach is
suitable for the MVP.

## Test Results

| Density | Approx. Hair Blades | Observed FPS |
|---------|--------------------:|-------------:|
| 30      | 8,000               | 40           |
| 60      | 16,000              | 40           |
| 120     | 32,000              | 36           |
| 240     | 64,000              | 32           |

Test resolution: 1280 × 720.
FPS measurements are approximate.

## Standalone Build

A Windows development build was also tested.
Approximately 20 FPS was observed, but different display
settings made direct comparison with the other results
unreliable.

## Findings

- Mesh-based hair rendering was feasible in the prototype.
- Increasing hair density generally reduced performance.
- Lower densities provided better performance.
- Performance should be tested again after integrating
  hair rendering into the full gameplay scene.

## MVP Recommendation

Use density 30–60 as the initial performance-conscious
configuration, adjusting according to visual quality.

Higher densities can be reconsidered after further
optimization and testing.

## Experiment Assets

- Assets/Scenes/Dev_HairPerformanceTest.unity
- Assets/Settings/Build Profiles/HairPerformanceTest_Windows.asset

## Limitations

These results are preliminary and do not establish
performance across different hardware configurations.
Testing conditions should be standardized for future
comparisons.

## Conclusion

The experiment supports continuing with the current
mesh-based hair approach for the MVP, while keeping
hair density configurable for performance optimization.
