@extends('layouts.app')
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary  rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.AddDistincts')</h4>
                    </div>

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('distincts.store') }}" method="POST">
                            @csrf
                            <div class="row ">
                                <div class="col-md-6 mb-3">
                                    <label for="regions_state_id" class="form-label fw-semibold">@lang('localizationkeys.RegionName')</label>
                                    <select name="regions_state_id" id="regions_state_id" style="height: 33px; font-size: 14px; padding: 2px 8px;"
                                        class="form-select @error('regions_state_id') is-invalid @enderror">
                                        <option value="">@lang('localizationkeys.SelectRegionStates')</option>

                                        @foreach ($regions as $region)
                                            <option value="{{ $region->id }}"
                                                {{ old('regions_state_id') == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('regions_state_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label for="distinct_name" class="form-label fw-semibold">@lang('localizationkeys.DistinctName')</label>
                                    <input type="text" name="distinct_name" id="distinct_name" style="font-size:16px;"
                                        class="my-form-control @error('distinct_name') is-invalid @enderror"
                                        placeholder="@lang('localizationkeys.EnterDistinctName')" value="{{ old('distinct_name') }}">
                                    @error('distinct_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                {{-- <div class="mb-3">
                                    <label for="order_no" class="form-label">@lang('localizationkeys.OrderNo')</label>
                                    <input type="number" name="order_no" id="order_no"
                                        class="form-control @error('order_no') is-invalid @enderror"
                                        value="{{ old('order_no') }}" required>

                                    @error('order_no')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div> --}}
                            </div>

                             <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                </button>
                                <a href="{{ route('distincts.index') }}" class="ms-2 btn btn-outline-danger">
                                    <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection
