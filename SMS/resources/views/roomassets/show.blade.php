@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row">
                    {{-- Main Content --}}
                    <div class="col-md-12">
                        <div class="row ">
                            <div class="col col-md-8">
                                <p class="my-2 text-secondary fw-bold " style="font-size: 12px">
                                    @lang('localizationkeys.AssetDetails'):<span
                                        style="color: #000;font-weight:initial; font-size: 12px;">
                                        {{ $roomAssetHeader->asset_header_name }}</span>
                                </p>
                                <p class="my-2 text-secondary fw-bold" style="font-size: 12px">
                                    @lang('localizationkeys.Grade'):<span
                                        style="color: #000;font-weight:initial; font-size: 12px;">{{ $roomAssetHeader->class->class_name ?? '- ' }}</span>
                                </p>
                                <p class="my-2 text-secondary fw-bold" style="font-size: 12px">
                                    @lang('localizationkeys.Remarks'):<span
                                        style="color: #000;font-weight:initial; font-size: 12px;">
                                        {{ $roomAssetHeader->remarks ?? '-' }}
                                </p>
                            </div>
                            <div class="col col-md-4 text-end mt-5">
                                <a href="{{ route('roomassets.list') }}" class="btn btn-outline-primary btn-sm">
                                    @lang('localizationkeys.BackToList')
                                </a>
                            </div>
                        </div>
                        <?php $totalCost = $roomAssetHeader->items->sum(function ($item) {
                             return $item->asset_cost * $item->number_of_count;
                              });
                        ?>
                        <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px; overflow: auto;">
                            <table class="table table-bordered table-hover bg-white-10 table-responsive">
                                <thead class="table-light">
                                    <tr>
                                        <th>@lang('localizationkeys.AssetName')</th>
                                        <th>@lang('localizationkeys.AssetType')</th>
                                        <th>@lang('localizationkeys.Count')</th>
                                        <th>@lang('localizationkeys.Cost')</th>
                                        <th>@lang('localizationkeys.PurchaseDate')</th>
                                        <th>@lang('localizationkeys.Status')</th>
                                        <th>@lang('localizationkeys.Remarks')</th>
                                        <th>@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @forelse ($roomAssetHeader->items as $item)
                                        <tr>
                                            <td>{{ $item->asset->asset_name ?? 'N/A' }}</td>
                                            <td>{{ $item->asset->asset_type ?? 'N/A' }}</td>
                                            <td>{{ $item->number_of_count }}</td>
                                            <td>{{number_format($item->asset_cost)  }}</td>
                                            <td>{{ $item->purchased_date ?? 'N/A' }}</td>
                                            <td>{{ $item->asset_status }}</td>
                                            <td>{{ $item->remarks ?? '-' }}</td>
                                            <td>
                                                @if (Auth::check() && Auth::user()->role == 'Admin')
                                                    {{-- Edit Button --}}
                                                    {{-- <a href="{{ route('roomassets.itemEdit', $item->id) }}"
                                                        class="btn btn-warning btn-sm">Edit</a> --}}

                                                    {{-- Delete Form --}}
                                                    <form action="{{ route('roomassets.itemDestroy', $item->id) }}" method="POST"
                                                        style="display:inline-block;"
                                                        onsubmit="return confirm('Are you sure to delete this item?');">
                                                        @csrf
                                                        @method('DELETE')
                                                        <input type="hidden" name="room_asset_header_id"
                                                            value="{{ $item->room_asset_header_id }}">
                                                        <button
                                                            class="btn btn-outline-danger btn-sm">@lang('localizationkeys.Delete')</button>
                                                    </form>
                                                @endif
                                            </td>
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="8" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                            <div class="d-flex" style="width: 100%;">
                                <div class="bg-white-10 py-2 px-2" style="width: fit-content; margin-left: auto;">
                                    <h6 class="fw-bold mb-0">
                                        @lang('localizationkeys.TotalCost'):
                                        <span class="text-danger ms-2">{{ number_format($totalCost) }}</span>
                                    </h6>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection