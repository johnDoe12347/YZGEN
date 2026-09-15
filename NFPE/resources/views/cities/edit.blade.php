@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary  rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.EditCity')</h4>
                    </div>

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('cities.update', $city->id) }}" method="POST">
                            @csrf
                            @method('PUT')
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.RegionStates')</label>
                                    <select name="regions_state_id" id="regions_state_id"
                                        class="form-select @error('regions_state_id') is-invalid @enderror" required>
                                        <option value="">Select Region</option>
                                        @foreach ($regions as $region)
                                            <option value="{{ $region->id }}"
                                                {{ old('regions_state_id', $city->township->distinct->regions_state_id) == $region->id ? 'selected' : '' }}>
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
                                    <select name="distinct_id" id="distinct_id"
                                        class="form-select @error('distinct_id') is-invalid @enderror" required>
                                        <option value="">Select Region First</option>
                                        @foreach ($distincts as $dist)
                                            <option value="{{ $dist->id }}"
                                                {{ old('distinct_id', $city->township->distinct_id) == $dist->id ? 'selected' : '' }}>
                                                {{ $dist->distinct_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('distinct_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.TownshipName')</label>
                                    <select name="township_id" id="township_id"
                                        class="form-select @error('township_id') is-invalid @enderror" required>
                                        <option value="">Select Distinct First</option>
                                        @foreach ($townships as $town)
                                            <option value="{{ $town->id }}"
                                                {{ old('township_id', $city->township_id) == $town->id ? 'selected' : '' }}>
                                                {{ $town->township_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('township_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.CityName')</label>
                                    <input type="text" name="city_name"
                                        class="form-control @error('city_name') is-invalid @enderror"
                                        value="{{ old('city_name', $city->city_name) }}" required>
                                    @error('city_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ route('cities.index') }}" class="ms-2 btn btn-outline-danger">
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
            const townshipSelect = document.getElementById('township_id');
            const initialRegionId =
                "{{ old('regions_state_id', $city->township->distinct->regions_state_id ?? '') }}";
            const initialDistinctId = "{{ old('distinct_id', $city->township->distinct_id ?? '') }}";
            const initialTownshipId = "{{ old('township_id', $city->township_id ?? '') }}";

            function loadDistincts(regionId, selectedDistinctId = null) {
                distinctSelect.innerHTML = '<option value="">Select Distinct</option>';
                townshipSelect.innerHTML = '<option value="">Select Township</option>';
                if (!regionId) return;

                fetch(`/distincts-by-region/${regionId}`)
                    .then(res => res.json())
                    .then(distincts => {
                        distincts.forEach(dist => {
                            const option = document.createElement('option');
                            option.value = dist.id;
                            option.textContent = dist.distinct_name;
                            distinctSelect.appendChild(option);
                        });

                        if (selectedDistinctId) {
                            distinctSelect.value = selectedDistinctId.toString();
                            loadTownships(selectedDistinctId,
                                initialTownshipId);
                        }
                    })
                    .catch(err => console.error(err));
            }

            function loadTownships(distinctId, selectedTownshipId = null) {
                townshipSelect.innerHTML = '<option value="">Select Township</option>';
                if (!distinctId) return;

                fetch(`/townships-by-distinct/${distinctId}`)
                    .then(res => res.json())
                    .then(townships => {
                        townships.forEach(town => {
                            const option = document.createElement('option');
                            option.value = town.id;
                            option.textContent = town.township_name;
                            townshipSelect.appendChild(option);
                        });

                        if (selectedTownshipId) {
                            townshipSelect.value = selectedTownshipId.toString();
                        }
                    })
                    .catch(err => console.error(err));
            }
            regionSelect.addEventListener('change', function() {
                loadDistincts(this.value);
            });

            distinctSelect.addEventListener('change', function() {
                loadTownships(this.value);
            });
            if (initialRegionId) {
                regionSelect.value = initialRegionId.toString();
                loadDistincts(initialRegionId, initialDistinctId);
            }
        });
    </script>
@endsection
