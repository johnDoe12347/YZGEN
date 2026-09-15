@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            
            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.AddCity')</h4>
                    </div>
                    @if (session('success'))
                        <div class="alert alert-success mt-3">
                            {{ session('success') }}
                        </div>
                    @endif
                    <div class="card-body px-4 py-3">
                        <form action="{{ route('cities.store') }}" method="POST">
                            @csrf
                            <div class="row">
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.RegionStates')</label>
                                    <select name="regions_state_id" id="regions_state_id"
                                        class="form-select @error('regions_state_id') is-invalid @enderror" required>
                                        <option value="">Select Region</option>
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
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Distinct')</label>
                                    <select name="distinct_id" id="distinct_id"
                                        class="form-select @error('distinct_id') is-invalid @enderror" required>
                                        <option value="">Select Region First</option>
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
                                    </select>
                                    @error('township_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-md-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.CityName')</label>
                                    <input type="text" name="city_name"
                                        class="form-control @error('city_name') is-invalid @enderror"
                                        placeholder="Enter city name" required>
                                    @error('city_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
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
            regionSelect.addEventListener('change', function() {
                const regionId = this.value;
                distinctSelect.innerHTML = '<option>Loading...</option>';
                townshipSelect.innerHTML = '<option>Select Distinct First</option>';

                if (regionId) {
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

                            @if (old('distinct_id'))
                                distinctSelect.value = "{{ old('distinct_id') }}";
                            @endif
                        })
                        .catch(err => {
                            console.error(err);
                            distinctSelect.innerHTML = '<option>Error loading distincts</option>';
                        });
                } else {
                    distinctSelect.innerHTML = '<option value="">Select Region First</option>';
                }
            });
            distinctSelect.addEventListener('change', function() {

                const distinctId = this.value;
                townshipSelect.innerHTML = '<option>Loading...</option>';

                if (distinctId) {
                    fetch(`/townships-by-distinct/${distinctId}`)
                        .then(res => res.json())
                        .then(townships => {
                            townshipSelect.innerHTML = '<option value="">Select Township</option>';

                            townships.forEach(town => {
                                townshipSelect.innerHTML +=
                                    `<option value="${town.id}">${town.township_name}</option>`;
                            });

                            @if (old('township_id'))
                                townshipSelect.value = "{{ old('township_id') }}";
                            @endif
                        });
                } else {
                    townshipSelect.innerHTML = '<option value="">Select Distinct First</option>';
                }
            });

            @if (old('regions_state_id'))
                regionSelect.dispatchEvent(new Event('change'));

                @if (old('distinct_id'))
                    setTimeout(() => {
                        distinctSelect.dispatchEvent(new Event('change'));
                    }, 400);
                @endif
            @endif

        });
    </script>
@endsection
