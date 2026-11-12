# VpBridge

VpBridge is a thin wrapper library for the VST3 interface, built using .NET10+ and NativeAOT.

[THIRD PARTY LICENSES](./THIRD-PARTY-LICENSES)

## Features

* Compatible with NET10+ NativeAOT
* Exposes the interfaces from VST3 version 3.8.1.
* Provides a data model that is synchronized between `IEditController` and `IProcessor`.
* Provides customizable default implementations for `IEditController` and `IProcessor`.

## User Guide

The official documentation for VST3 is https://steinbergmedia.github.io/vst3_dev_portal/pages/

## User Interface

VpBridge does not include a UI framework.
