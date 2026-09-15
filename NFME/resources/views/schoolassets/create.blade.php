@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary rounded-top-4">
                        <p class="mb-0 fw-bold" style="font-size: 20px">@lang('localizationkeys.AddSchoolAsset')</p>
                    </div>

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('schoolassets.store') }}" method="POST">
                            @csrf
                            <div class="row d-flex">
                                <div class="col-md-6 mb-3">
                                    <label for="asset_name"
                                        class="form-label fw-semibold">@lang('localizationkeys.AssetName')</label>
                                    <input type="text" name="asset_name" id="asset_name"
                                        class="form-control @error('asset_name') is-invalid @enderror"
                                        value="{{ old('asset_name') }}" required>
                                    @error('asset_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                <div class="col-md-6 mb-3">
                                    <label for="asset_type"
                                        class="form-label fw-semibold">@lang('localizationkeys.AssetType')</label>
                                    <input type="text" name="asset_type" id="asset_type"
                                        class="form-control @error('asset_type') is-invalid @enderror"
                                        value="{{ old('asset_type') }}">
                                    @error('asset_type')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>

                            <div class="d-flex justify-content-start mt-4">
                                <a href="{{ route('schoolassets.index') }}" class="btn btn-secondary me-2">
                                    <i class="bi bi-arrow-left-circle"></i> @lang('localizationkeys.Back')
                                </a>
                                <button type="submit" class="btn btn-primary">
                                    <i class="bi bi-check-circle"></i> @lang('localizationkeys.Save')
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </div>

        </div>
    </div>
@endsection