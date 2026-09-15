@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-4">
                    {{-- Main Content --}}
                    <div class="col-md-12">
                        <p class="fw-bold my-2" style="font-size: 20px "> @lang('localizationkeys.AssetList')</p>
                        @if (session()->has('success'))
                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                {{ session('success') }}
                                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                            </div>
                        @endif
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">

                            @if (Auth::check() && Auth::user()->role == 'Admin')
                                <div class="d-flex justify-content-end align-items-center">
                                    <a href="{{ route('roomassets.create') }}" class="btn btn-outline-primary mb-3 btn">
                                        @lang('localizationkeys.AddNew')</a>
                                </div>
                                {{-- Pagination Links
                                <div class="d-flex justify-content-center">
                                    {{ $headers->links() }}
                                </div> --}}
                            @endif
                            <div style="max-height: 500px; overflow-y: auto;">
                                <table class="table table-bordered bg-white-10">
                                    <thead style="position: sticky; top: 0; z-index: 2;" class="table-light">
                                        <tr>
                                            <th>#</th>
                                            <th>@lang('localizationkeys.AssetName')</th>
                                            <th>@lang('localizationkeys.Class')</th>
                                            <th>@lang('localizationkeys.Section')</th>
                                            <th>@lang('localizationkeys.Remarks')</th>
                                            <th>@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        @forelse($headers as $index => $header)
                                            <tr>
                                                <td>{{ $index + 1 }}</td>
                                                <td>{{ $header->asset_header_name }}</td>
                                                <td>{{ $header->class->class_name ?? '-' }}</td>
                                                <td>{{ $header->section->section_name ?? '-' }}</td>
                                                <td>{{ $header->remarks ?? '-' }}</td>
                                                <td>
                                                    <a href="{{ route('roomassets.show', $header->id) }}"
                                                        class="btn btn-outline-primary btn-sm">@lang('localizationkeys.ViewItem')</a>
                                                    @if (Auth::check() && Auth::user()->role == 'Admin')
                                                        <a href="{{ route('roomassets.edit', $header->id) }}"
                                                            class="btn btn-outline-primary btn-sm">@lang('localizationkeys.Edit')</a>

                                                        <form action="{{ route('roomassets.destroy', $header->id) }}" method="POST"
                                                            style="display:inline-block"
                                                            onsubmit="return confirm('Are you sure to delete?');">
                                                            @csrf
                                                            @method('DELETE')
                                                            <button type="submit"
                                                                class="btn btn-outline-danger btn-sm">@lang('localizationkeys.Delete')</button>
                                                        </form>
                                                    @endif
                                                </td>
                                            </tr>

                                        @empty
                                            <tr>
                                                <td colspan="5" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                            </tr>
                                        @endforelse
                                    </tbody>
                                </table>
                                <div class="bg-white-10 py-2 px-2" style="width: fit-content; margin-left: auto;">
                                    <h6 class="fw-bold mb-0">
                                        @lang('localizationkeys.TotalCost'):
                                        <span class="text-danger ms-2">{{ number_format($totalCost) }}</span>
                                    </h6>
                                    {{-- <strong>@lang('localizationkeys.TotalCost'):</strong> {{ $totalCost }} --}}
                                    {{$headers->links()}}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection