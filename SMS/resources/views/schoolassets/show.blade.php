@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <h1>@lang('localizationkeys.SchoolAssetDetails')</h1>
                <div class="card">
                    <div class="card-body">
                        <h5 class="card-title">{{ $asset->asset_name }}</h5>
                        <p class="card-text"><strong>@lang('localizationkeys.Type'):</strong> {{ $asset->asset_type }}</p>
                        <a href="{{ route('schoolassets.edit', $asset->id) }}"
                            class="btn btn-warning">@lang('localizationkeys.Edit')</a>
                        <a href="{{ route('schoolassets.index') }}"
                            class="btn btn-secondary">@lang('localizationkeys.Back')</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection