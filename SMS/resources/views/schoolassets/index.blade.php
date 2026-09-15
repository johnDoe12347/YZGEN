@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.SchoolAsset')</p>
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="d-flex justify-content-end align-items-center">
                        <a href="{{ route('schoolassets.create') }}" class="btn btn-outline-primary mb-3">@lang('localizationkeys.AddAsset')</a>
                    </div>
                    <div class="table-responsive">
                    <table class="table table-bordered bg-white-10">
                        <thead class="table-light">
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.Name')</th>
                                <th>@lang('localizationkeys.Type')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach($assets as $index => $asset)
                                <tr>
                                    <td>{{ $assets->firstItem() + $index }}</td>
                                    <td>{{ $asset->asset_name }}</td>
                                    <td>{{ $asset->asset_type }}</td>
                                    <td>
                                        <a href="{{ route('schoolassets.edit', $asset->id) }}"
                                            class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                        <form action="{{ route('schoolassets.destroy', $asset->id) }}" method="POST"
                                            style="display:inline-block;">
                                            @csrf
                                            @method('DELETE')
                                            <button type="submit" class="btn btn-sm btn-outline-danger"
                                                onclick="return confirm('Are you sure?')">@lang('localizationkeys.Delete')</button>
                                        </form>
                                    </td>
                                </tr>
                            @endforeach
                        </tbody>
                    </table>
                    </div>
                    <div class="mt-3">
                        {{ $assets->links() }}
                </div>
            </div>
        </div>
    </div>
@endsection