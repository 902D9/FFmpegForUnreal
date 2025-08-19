// Fill out your copyright notice in the Description page of Project Settings.

using System.IO;
using UnrealBuildTool;

public class FFmpegForUnrealLibrary : ModuleRules
{
	public FFmpegForUnrealLibrary(ReadOnlyTargetRules Target) : base(Target)
	{
		Type = ModuleType.External;

		if (Target.Platform == UnrealTargetPlatform.Win64)
		{
			PublicIncludePaths.Add(Path.Combine(ModuleDirectory, "ffmpeg/include"));
			PublicAdditionalLibraries.Add(Path.Combine(ModuleDirectory, "ffmpeg/lib/avcodec.lib"));
			PublicAdditionalLibraries.Add(Path.Combine(ModuleDirectory, "ffmpeg/lib/avformat.lib"));
			RuntimeDependencies.Add(Path.Combine(ModuleDirectory, "ffmpeg/bin/avcodec-62.dll"));
			
			// Ensure that the DLL is staged along with the executable
			// RuntimeDependencies.Add("$(PluginDir)/Binaries/ThirdParty/FFmpegForUnrealLibrary/Win64/ExampleLibrary.dll");
		}
	}
}