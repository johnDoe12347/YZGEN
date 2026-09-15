@extends('layouts.app')
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.EditTownship')</h4>
                    </div>
                    <div class="card-body px-4 py-3">
                        <form action="{{ route('townships.update', $township->id) }}" method="POST">
                            @csrf
                            @method('PUT')
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.RegionStates')</label>

                                    <select name="regions_state_id" id="regions_state_id" style="height: 33px; font-size: 14px; padding: 2px 8px;"
                                        class="form-select @error('regions_state_id') is-invalid @enderror">
                                        <option value="">@lang('localizationkeys.SelectRegionStates')</option>

                                        @foreach ($regions as $region)
                                            <option value="{{ $region->id }}"
                                                {{ old('regions_state_id', $township->distinct->regions_state_id) == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('regions_state_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Distinct')</label>

                                    <select name="distinct_id" id="distinct_id" style="height: 33px; font-size: 14px; padding: 2px 8px;"
                                        class="form-select @error('distinct_id') is-invalid @enderror">
                                        <option value="">@lang('localizationkeys.SelectDistinct')</option>
                                        @foreach ($distincts as $dist)
                                            <option value="{{ $dist->id }}"
                                                {{ old('distinct_id', $township->distinct_id) == $dist->id ? 'selected' : '' }}>
                                                {{ $dist->distinct_name }}
                                            </option>
                                        @endforeach
                                    </select>

                                    @error('distinct_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Township')</label>
                                    <input type="text" name="township_name" id="township_name" style="font-size:16px;"
                                        class="my-form-control @error('township_name') is-invalid @enderror"
                                        value="{{ old('township_name', $township->township_name) }}">

                                    @error('township_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ route('townships.index') }}" class="ms-2 btn btn-outline-danger">
                                    <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function() {

            const regionSelect = document.getElementById('regions_state_id');
            const distinctSelect = document.getElementById('distinct_id');

            function loadDistincts(regionId, selectedDistinct = null) {

                if (!regionId) {
                    distinctSelect.innerHTML = '<option value="">Select Region First</option>';
                    return;
                }
                distinctSelect.innerHTML = '<option>Loading...</option>';
                fetch(`/distincts-by-region/${regionId}`)
                    .then(res => res.json())
                    .then(distincts => {
                        distinctSelect.innerHTML = '<option value="">Select Distinct</option>';

                        distincts.forEach(dist => {
                            const option = document.createElement('option');
                            option.value = dist.id;
                            option.textContent = dist.distinct_name;
                            distinctSelect.appendChild(option);
                        });
                        // Preselect when editing
                        if (selectedDistinct) {
                            distinctSelect.value = selectedDistinct;
                        }
                    })
                    .catch(() => {
                        distinctSelect.innerHTML = '<option>Error loading distincts</option>';
                    });
            }
            // When region changes
            regionSelect.addEventListener('change', function() {
                loadDistincts(this.value);
            });
            // Auto-load distincts for edit
            loadDistincts(
                regionSelect.value,
                "{{ old('distinct_id', $township->distinct_id) }}"
            );

        });
    </script>
@endsection
