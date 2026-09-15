@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <h1>@lang('localizationkeys.EditSchoolAsset')</h1>
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('schoolassets.update', $asset->id) }}" method="POST">
                        @csrf
                        @method('PUT')
                        <div class="mb-3">
                            <label for="asset_name" class="form-label">@lang('localizationkeys.AssetName')</label>
                            <input type="text" name="asset_name" class="form-control"
                                value="{{ old('asset_name', $asset->asset_name) }}" required>
                            @error('asset_name')
                                <div class="text-danger">{{ $message }}</div>
                            @enderror
                        </div>
                        <div class="mb-3">
                            <label for="asset_type" class="form-label">@lang('localizationkeys.AssetType')</label>
                            <input type="text" name="asset_type" class="form-control"
                                value="{{ old('asset_type', $asset->asset_type) }}">
                            @error('asset_type')
                                <div class="text-danger">{{ $message }}</div>
                            @enderror
                        </div>
                        <button type="submit" class="btn btn-outline-primary">
                            @lang('localizationkeys.Update')</button>
                        <a href="{{ route('schoolassets.index') }}"
                            class="btn btn-outline-danger">
                            @lang('localizationkeys.Cancel')</a>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection