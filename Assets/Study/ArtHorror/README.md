# Teaching skull / horror dressing

Original meshes authored for Unfinished Study from the general proportions in the user's supplied teaching-skeleton reference (2 November 2026).

The reference guides the rounded cranium, narrower cheek/jaw silhouette, recessed sockets and separate tooth rows. It is a visual art reference, not a claim of medical anatomical accuracy. No third-party model was downloaded or traced.

`Tools/build_reference_skull.py` creates four OBJ parts with smooth gradient normals. `StudyHorrorArtBuilder` imports them and builds the reusable prefab. The existing skull pivot and gameplay remain in place. `LowerTeeth` and `ReferenceJaw` move together in the capture sequence.

`StainedSurface.shader` places blood in model coordinates so it follows the anatomy in ordinary play and close-up captures. `BloodDecal.shader` supplies deterministic irregular environment marks, without external raster textures. `StudyHorrorDressing` owns and releases runtime material instances and the decal mesh on scene unload.

4 November material pass: the cranium is hollow and has a missing crown segment that breaks its silhouette. Fracture lobes, local erosion and jaw damage are actual mesh geometry. Nonperiodic surface weathering avoids repeating corrugations. Dry bone uses lower smoothness than the wet portions of its blood staining.
